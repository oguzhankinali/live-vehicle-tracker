using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Workers;

public sealed class DbWriterWorker(
    IVehicleWriteQueueReader queue,
    IVehiclePositionWriter writer,
    ISystemMetricsService metrics,
    ILogger<DbWriterWorker> logger) : BackgroundService
{
    private const string DataExceptionSqlStateClass = "22";
    private const string IntegrityConstraintSqlStateClass = "23";
    private const int RetryBackoffMultiplier = 2;

    private static readonly TimeSpan InitialRetryDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan DrainTimeout = TimeSpan.FromSeconds(25);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Shutdown does not cancel writes at once; queued batches get DrainTimeout to reach the database.
        using var drainCts = new CancellationTokenSource();
        using var registration = stoppingToken.Register(() => drainCts.CancelAfter(DrainTimeout));

        var rejectedRecords = 0L;

        try
        {
            await foreach (var batch in queue.ReadAllAsync(drainCts.Token))
            {
                rejectedRecords += await WriteWithRetryAsync(batch, drainCts.Token);
            }

            logger.LogInformation("Write queue drained. Rejected records: {Rejected}.", rejectedRecords);
        }
        catch (OperationCanceledException) when (drainCts.IsCancellationRequested)
        {
            logger.LogError(
                "Write queue was not drained in time. The active batch and {Pending} pending batch(es) are lost. Rejected records: {Rejected}.",
                queue.PendingBatchCount,
                rejectedRecords);
        }
    }

    /// <returns>The number of records the database rejected permanently.</returns>
    private async Task<long> WriteWithRetryAsync(
        IReadOnlyList<VehiclePositionRecord> batch,
        CancellationToken cancellationToken)
    {
        var delay = InitialRetryDelay;

        while (true)
        {
            try
            {
                metrics.RecordRecordsWritten(await writer.WriteAsync(batch, cancellationToken));
                return 0;
            }
            catch (PostgresException exception) when (IsCausedByData(exception))
            {
                return await IsolateRejectedRecordAsync(batch, exception, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogWarning(
                    exception,
                    "Database write failed for {Count} record(s); retrying in {Delay}.",
                    batch.Count,
                    delay);

                await Task.Delay(delay, cancellationToken);

                delay = TimeSpan.FromTicks(Math.Min(delay.Ticks * RetryBackoffMultiplier, MaxRetryDelay.Ticks));
            }
        }
    }

    /// <summary>Splits the batch in half until the single bad record is found, so the others are kept.</summary>
    private async Task<long> IsolateRejectedRecordAsync(
        IReadOnlyList<VehiclePositionRecord> batch,
        PostgresException exception,
        CancellationToken cancellationToken)
    {
        if (batch.Count == 1)
        {
            logger.LogError(
                exception,
                "Record {EntityId} was rejected with SQLSTATE {SqlState} and skipped.",
                batch[0].FeedEntityId,
                exception.SqlState);

            return 1;
        }

        var middle = batch.Count / 2;

        return await WriteWithRetryAsync(batch.Take(middle).ToList(), cancellationToken)
            + await WriteWithRetryAsync(batch.Skip(middle).ToList(), cancellationToken);
    }

    private static bool IsCausedByData(PostgresException exception) =>
        exception.SqlState.StartsWith(DataExceptionSqlStateClass, StringComparison.Ordinal)
        || exception.SqlState.StartsWith(IntegrityConstraintSqlStateClass, StringComparison.Ordinal);
}
