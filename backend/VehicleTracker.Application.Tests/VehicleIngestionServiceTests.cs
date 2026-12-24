using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Ingestion;
using VehicleTracker.Domain.Entities;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleIngestionServiceTests
{
    private readonly IVehicleFeedService _feed = Substitute.For<IVehicleFeedService>();
    private readonly IVehicleWriteQueue _queue = Substitute.For<IVehicleWriteQueue>();
    private readonly IVehicleLiveStateStore _liveStore = Substitute.For<IVehicleLiveStateStore>();
    private readonly IVehiclePublisher _publisher = Substitute.For<IVehiclePublisher>();
    private readonly ISystemMetricsService _metrics = Substitute.For<ISystemMetricsService>();
    private readonly VehicleIngestionService _service;

    public VehicleIngestionServiceTests()
    {
        _feed.FetchLatestPositionsAsync(Arg.Any<CancellationToken>()).Returns(new VehicleFeedResult(
            Records: [TestVehicles.Create()],
            FeedTimestamp: TestVehicles.Now,
            ReceivedAtUtc: TestVehicles.Now,
            PayloadSizeBytes: 100,
            PayloadSha256: "payload-1",
            Duration: TimeSpan.Zero));

        _service = new VehicleIngestionService(
            _feed,
            new SnapshotChangeDetector(),
            _queue,
            _liveStore,
            _publisher,
            _metrics,
            Options.Create(new IngestionOptions()),
            NullLogger<VehicleIngestionService>.Instance);
    }

    [Fact]
    public async Task NewRecords_AreQueuedForStorageBeforeTheyAreShown()
    {
        await _service.IngestOnceAsync();

        Received.InOrder(() =>
        {
            _queue.EnqueueAsync(AnyBatch(), Arg.Any<CancellationToken>());
            _liveStore.Update(AnyBatch());
            _publisher.PublishUpdates(AnyBatch());
        });
        _metrics.Received(1).RecordSuccessfulPoll();
    }

    [Fact]
    public async Task UnchangedSnapshot_IsProcessedOnce()
    {
        await _service.IngestOnceAsync();
        await _service.IngestOnceAsync();

        await _queue.Received(1).EnqueueAsync(AnyBatch(), Arg.Any<CancellationToken>());
        _publisher.Received(1).PublishUpdates(AnyBatch());
        _metrics.Received(2).RecordSuccessfulPoll();
    }

    [Fact]
    public async Task RejectedByQueue_IsNotShownAndIsRetriedOnTheNextPoll()
    {
        _queue.EnqueueAsync(AnyBatch(), Arg.Any<CancellationToken>()).Returns(
            _ => throw new InvalidOperationException("queue failure"),
            _ => ValueTask.CompletedTask);

        await _service.IngestOnceAsync();

        _liveStore.DidNotReceive().Update(AnyBatch());
        _publisher.DidNotReceive().PublishUpdates(AnyBatch());
        _metrics.Received(1).RecordFailedPoll();

        await _service.IngestOnceAsync();

        _liveStore.Received(1).Update(AnyBatch());
        _metrics.Received(1).RecordSuccessfulPoll();
    }

    [Fact]
    public async Task UnavailableFeed_IsCountedAsFailedPoll()
    {
        _feed.FetchLatestPositionsAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("feed is down"));

        await _service.IngestOnceAsync();

        _metrics.Received(1).RecordFailedPoll();
        _metrics.DidNotReceive().RecordSuccessfulPoll();
    }

    private static IReadOnlyList<VehiclePositionRecord> AnyBatch() =>
        Arg.Any<IReadOnlyList<VehiclePositionRecord>>();
}
