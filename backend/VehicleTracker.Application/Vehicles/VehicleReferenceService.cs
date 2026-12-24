using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleReferenceService(ITransitReferenceProvider provider) : IVehicleReferenceService
{
    public async Task<VehicleReferenceDto> GetAsync(
        VehicleReferenceRequest request,
        CancellationToken cancellationToken = default)
    {
        var line = FindAsync(request.RouteId, provider.GetLineAsync, cancellationToken);
        var stop = FindAsync(request.StopId, provider.GetStopAsync, cancellationToken);
        var trip = FindAsync(request.TripId, provider.GetTripAsync, cancellationToken);

        return new VehicleReferenceDto(await line, await stop, await trip);
    }

    private static Task<T?> FindAsync<T>(
        string? id,
        Func<string, CancellationToken, Task<T?>> find,
        CancellationToken cancellationToken) where T : class
    {
        return string.IsNullOrWhiteSpace(id)
            ? Task.FromResult<T?>(null)
            : find(id, cancellationToken);
    }
}
