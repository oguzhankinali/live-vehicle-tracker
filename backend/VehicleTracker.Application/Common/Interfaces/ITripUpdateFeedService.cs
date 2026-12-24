using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ITripUpdateFeedService
{
    Task<IReadOnlyList<TripUpdate>> FetchTripUpdatesAsync(CancellationToken cancellationToken = default);
}
