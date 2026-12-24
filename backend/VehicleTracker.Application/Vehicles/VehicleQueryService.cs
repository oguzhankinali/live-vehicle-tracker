using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleQueryService(
    IVehicleLiveStateStore liveStore,
    ITransitReferenceProvider references) : IVehicleQueryService
{
    public IReadOnlyList<VehiclePositionDto> GetLatest() =>
        liveStore.GetAllLatest().Select(VehiclePositionDto.From).ToList();

    public async Task<IReadOnlyList<VehiclePositionDto>> SearchAsync(
        VehicleSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Route) && string.IsNullOrWhiteSpace(request.Search))
        {
            return GetLatest();
        }

        var lines = await references.GetLinesAsync(cancellationToken);

        LineDto? FindLine(VehiclePositionRecord vehicle) =>
            vehicle.RouteId is { } routeId ? lines?.GetValueOrDefault(routeId) : null;

        return liveStore.GetAllLatest()
            .Where(vehicle => VehicleFilter.Matches(vehicle, FindLine(vehicle), request.Route, request.Search))
            .Select(VehiclePositionDto.From)
            .ToList();
    }
}
