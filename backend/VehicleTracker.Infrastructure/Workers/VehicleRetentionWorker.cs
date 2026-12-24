using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.Infrastructure.Workers;

public sealed class VehicleRetentionWorker(
    IVehicleRetentionService retentionService,
    IVehicleLiveStateStore liveStore,
    TimeProvider timeProvider,
    IOptions<IngestionOptions> options,
    ILogger<VehicleRetentionWorker> logger) : PeriodicWorker(options.Value.CleanupInterval, logger)
{
    protected override async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        var threshold = timeProvider.GetUtcNow().UtcDateTime - options.Value.Retention;

        liveStore.PruneStaleVehicles(threshold);

        var droppedChunks = await retentionService.DropChunksOlderThanAsync(threshold, cancellationToken);

        if (droppedChunks > 0)
        {
            logger.LogInformation("Retention dropped {Count} expired chunk(s).", droppedChunks);
        }
    }
}
