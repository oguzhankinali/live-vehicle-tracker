using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ITripProgressService
{
    /// <returns>Null when the trip has no realtime data.</returns>
    Task<TripProgressDto?> GetAsync(string tripId, CancellationToken cancellationToken = default);
}
