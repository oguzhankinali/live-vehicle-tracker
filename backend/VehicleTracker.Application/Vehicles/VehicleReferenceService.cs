using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleReferenceService(ITransitReferenceProvider provider) : IVehicleReferenceService
{
    public async Task<VehicleReferenceDto> GetAsync(
        VehicleReferenceRequest request,
        CancellationToken cancellationToken = default)
    {
        var stopName = GetStopNameAsync(request.StopId, cancellationToken);
        var trip = string.IsNullOrWhiteSpace(request.TripId)
            ? Task.FromResult<TripReferenceDto?>(null)
            : provider.GetTripAsync(request.TripId, cancellationToken);

        return new VehicleReferenceDto(await stopName, await trip);
    }

    private async Task<string?> GetStopNameAsync(string? stopId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(stopId))
        {
            return null;
        }

        var names = await provider.GetStopNamesAsync([stopId], cancellationToken);

        return names.GetValueOrDefault(stopId);
    }
}
