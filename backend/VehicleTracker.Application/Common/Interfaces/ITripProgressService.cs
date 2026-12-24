using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ITripProgressService
{
    /// <param name="serviceDate">The day the trip belongs to. Today (UTC) when missing.</param>
    /// <returns>Null when that run of the trip has no realtime data.</returns>
    Task<TripProgressDto?> GetAsync(
        string tripId,
        DateOnly? serviceDate,
        CancellationToken cancellationToken = default);
}
