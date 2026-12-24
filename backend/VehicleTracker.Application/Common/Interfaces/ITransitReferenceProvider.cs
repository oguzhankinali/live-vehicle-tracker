using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

/// <summary>Looks up human readable names. Returns null when a name is unknown or unavailable.</summary>
public interface ITransitReferenceProvider
{
    Task<LineReferenceDto?> GetLineAsync(string lineId, CancellationToken cancellationToken = default);

    Task<StopReferenceDto?> GetStopAsync(string quayId, CancellationToken cancellationToken = default);

    Task<TripReferenceDto?> GetTripAsync(string tripId, CancellationToken cancellationToken = default);
}
