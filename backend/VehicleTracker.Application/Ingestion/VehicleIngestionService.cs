using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;

namespace VehicleTracker.Application.Ingestion;

public sealed class VehicleIngestionService(
    IVehicleFeedService feedService,
    ISnapshotChangeDetector changeDetector,
    IVehicleWriteQueue writeQueue,
    IVehicleLiveStateStore liveStore,
    IVehiclePublisher publisher,
    ISystemMetricsService metrics,
    IOptions<IngestionOptions> options,
    ILogger<VehicleIngestionService> logger) : IVehicleIngestionService
{
    public async Task IngestOnceAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await ProcessSnapshotAsync(cancellationToken);
            metrics.RecordSuccessfulPoll();
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            metrics.RecordFailedPoll();
            logger.LogWarning(exception, "Vehicle poll failed; it will be retried on the next tick.");
        }
    }

    private async Task ProcessSnapshotAsync(CancellationToken cancellationToken)
    {
        var feed = await feedService.FetchLatestPositionsAsync(cancellationToken);
        var detection = changeDetector.Detect(feed, options.Value.Retention);

        if (detection.Disposition == SnapshotDisposition.DuplicatePayload)
        {
            return;
        }

        if (detection.Accepted.Count > 0)
        {
            // The write queue comes first: nothing is shown live that was not accepted for storage.
            await writeQueue.EnqueueAsync(detection.Accepted, cancellationToken);
            liveStore.Update(detection.Accepted);
            publisher.PublishUpdates(detection.Accepted);
        }

        // Acknowledged last, so a failure above makes the next poll retry the same records.
        changeDetector.Acknowledge(detection.Accepted, feed.PayloadSha256);

        logger.LogInformation(
            "Vehicle poll: total={Total}, accepted={Accepted}, outsideRetention={Stale}, invalid={Invalid}, duration={DurationMs}ms",
            feed.Records.Count,
            detection.Accepted.Count,
            detection.SkippedOutsideRetention,
            feed.TotalSkipped,
            (int)feed.Duration.TotalMilliseconds);
    }
}
