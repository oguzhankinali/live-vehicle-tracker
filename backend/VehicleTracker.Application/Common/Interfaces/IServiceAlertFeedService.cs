using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IServiceAlertFeedService
{
    Task<ServiceAlertFeedResult> FetchAlertsAsync(CancellationToken cancellationToken = default);
}
