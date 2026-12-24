using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

/// <summary>Looks up timetable data and names. Returns null when something is unknown or unavailable.</summary>
public interface ITransitReferenceProvider
{
    Task<LineReferenceDto?> GetLineAsync(string lineId, CancellationToken cancellationToken = default);

    Task<StopReferenceDto?> GetStopAsync(string quayId, CancellationToken cancellationToken = default);

    Task<TripReferenceDto?> GetTripAsync(string tripId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlannedCall>?> GetPlannedCallsAsync(
        string tripId,
        DateOnly serviceDate,
        CancellationToken cancellationToken = default);
}
