using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Persistence;
using VehicleTracker.Infrastructure.Workers;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class DbWriterWorkerTests
{
    private const string NotNullViolation = "23502";

    // Generous on purpose: a busy CI machine must not turn a slow thread pool into a failure.
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private readonly DbWriteQueue _queue = new(NullLogger<DbWriteQueue>.Instance, capacity: 4);
    private readonly IVehiclePositionWriter _writer = Substitute.For<IVehiclePositionWriter>();
    private readonly ISystemMetricsService _metrics = Substitute.For<ISystemMetricsService>();

    [Fact]
    public async Task Shutdown_WritesTheActiveAndThePendingBatches()
    {
        var firstWriteStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        _writer.WriteAsync(default!, default).ReturnsForAnyArgs(async _ =>
        {
            firstWriteStarted.TrySetResult();
            await release.Task;
            return 1;
        });

        await _queue.EnqueueAsync([TestVehicles.Create("1")]);
        await _queue.EnqueueAsync([TestVehicles.Create("2")]);

        using var worker = CreateWorker();
        await worker.StartAsync(CancellationToken.None);
        await firstWriteStarted.Task.WaitAsync(Timeout);

        _queue.Complete();
        var stop = worker.StopAsync(CancellationToken.None);
        release.SetResult();
        await stop.WaitAsync(Timeout);

        _metrics.Received(2).RecordRecordsWritten(1);
        Assert.Equal(0, _queue.PendingBatchCount);
    }

    [Fact]
    public async Task TemporaryFailure_IsRetriedUntilTheBatchIsWritten()
    {
        _writer.WriteAsync(default!, default).ReturnsForAnyArgs(
            _ => throw new NpgsqlException("database is down"),
            _ => Task.FromResult(1));

        await RunToCompletionAsync(TestVehicles.Create());

        await _writer.ReceivedWithAnyArgs(2).WriteAsync(default!, default);
        _metrics.Received(1).RecordRecordsWritten(1);
    }

    [Fact]
    public async Task RecordRejectedByTheDatabase_DoesNotTakeTheRestOfTheBatchWithIt()
    {
        var written = new List<string>();

        _writer.WriteAsync(default!, default).ReturnsForAnyArgs(call =>
        {
            var records = call.Arg<IReadOnlyList<VehiclePositionRecord>>();

            if (records.Any(record => record.VehicleId == "bad"))
            {
                throw new PostgresException("rejected", "ERROR", "ERROR", NotNullViolation);
            }

            written.AddRange(records.Select(record => record.VehicleId));
            return Task.FromResult(records.Count);
        });

        await RunToCompletionAsync(
            TestVehicles.Create("1"),
            TestVehicles.Create("2"),
            TestVehicles.Create("bad"),
            TestVehicles.Create("3"));

        Assert.Equal(["1", "2", "3"], written);
    }

    private async Task RunToCompletionAsync(params VehiclePositionRecord[] batch)
    {
        await _queue.EnqueueAsync(batch);
        _queue.Complete();

        using var worker = CreateWorker();
        await worker.StartAsync(CancellationToken.None);
        await worker.ExecuteTask!.WaitAsync(Timeout);
    }

    private DbWriterWorker CreateWorker() =>
        new(_queue, _writer, _metrics, NullLogger<DbWriterWorker>.Instance);
}
