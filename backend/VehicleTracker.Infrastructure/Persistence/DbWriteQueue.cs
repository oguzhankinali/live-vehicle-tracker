using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Persistence;

/// <summary>
/// When the database is down for so long that the queue fills up, the oldest batches are dropped. The
/// history then has a gap, but the live map never waits for the database.
/// </summary>
public sealed class DbWriteQueue :
    IVehicleWriteQueue,
    IVehicleWriteQueueReader
{
    private const int DefaultCapacity = 1000;

    private readonly Channel<IReadOnlyList<VehiclePositionRecord>> _channel;

    public DbWriteQueue(ILogger<DbWriteQueue> logger, int capacity = DefaultCapacity)
    {
        _channel = Channel.CreateBounded<IReadOnlyList<VehiclePositionRecord>>(
            new BoundedChannelOptions(capacity)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            },
            dropped => logger.LogWarning("Write queue is full; {Count} record(s) were dropped.", dropped.Count));
    }

    public int PendingBatchCount => _channel.Reader.Count;

    public void Complete()
    {
        _channel.Writer.TryComplete();
    }

    public ValueTask EnqueueAsync(
        IReadOnlyList<VehiclePositionRecord> batch,
        CancellationToken cancellationToken = default)
    {
        return _channel.Writer.WriteAsync(batch, cancellationToken);
    }

    public IAsyncEnumerable<IReadOnlyList<VehiclePositionRecord>> ReadAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}
