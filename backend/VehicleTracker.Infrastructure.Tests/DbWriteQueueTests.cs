using System.Threading.Channels;
using Microsoft.Extensions.Logging.Abstractions;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Persistence;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class DbWriteQueueTests
{
    private readonly DbWriteQueue _queue = new(NullLogger<DbWriteQueue>.Instance, capacity: 2);

    [Fact]
    public async Task PendingBatchCount_FollowsWritesAndReads()
    {
        await EnqueueAsync("vehicle-1");
        await EnqueueAsync("vehicle-2");
        Assert.Equal(2, _queue.PendingBatchCount);

        await using var reader = _queue.ReadAllAsync().GetAsyncEnumerator();
        await reader.MoveNextAsync();

        Assert.Equal("vehicle-1", reader.Current[0].VehicleId);
        Assert.Equal(1, _queue.PendingBatchCount);
    }

    [Fact]
    public async Task FullQueue_DropsTheOldestBatchInsteadOfWaiting()
    {
        await EnqueueAsync("vehicle-1");
        await EnqueueAsync("vehicle-2");

        var write = EnqueueAsync("vehicle-3");

        Assert.True(write.IsCompletedSuccessfully);
        _queue.Complete();
        Assert.Equal(["vehicle-2", "vehicle-3"], await ReadVehicleIdsAsync());
    }

    [Fact]
    public async Task Complete_KeepsQueuedBatchesAndRejectsNewOnes()
    {
        await EnqueueAsync("vehicle-1");

        _queue.Complete();

        Assert.Equal(["vehicle-1"], await ReadVehicleIdsAsync());
        await Assert.ThrowsAsync<ChannelClosedException>(async () => await EnqueueAsync("vehicle-2"));
    }

    private ValueTask EnqueueAsync(string vehicleId) => _queue.EnqueueAsync([TestVehicles.Create(vehicleId)]);

    private async Task<List<string>> ReadVehicleIdsAsync()
    {
        var vehicleIds = new List<string>();

        await foreach (IReadOnlyList<VehiclePositionRecord> batch in _queue.ReadAllAsync())
        {
            vehicleIds.Add(batch[0].VehicleId);
        }

        return vehicleIds;
    }
}
