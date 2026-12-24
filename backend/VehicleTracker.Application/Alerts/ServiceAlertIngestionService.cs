using Microsoft.Extensions.Logging;
using VehicleTracker.Application.Common.Interfaces;

namespace VehicleTracker.Application.Alerts;

public sealed class ServiceAlertIngestionService(
    IServiceAlertFeedService feedService,
    IServiceAlertStore store,
    IServiceAlertPublisher publisher,
    ILogger<ServiceAlertIngestionService> logger) : IServiceAlertIngestionService
{
    public async Task IngestOnceAsync(CancellationToken cancellationToken = default)
    {
        var feed = await feedService.FetchAlertsAsync(cancellationToken);

        if (!store.TryReplace(feed))
        {
            return;
        }

        publisher.PublishAlertsChanged();
        logger.LogInformation("Service alerts changed: {Count} published.", feed.Alerts.Count);
    }
}
