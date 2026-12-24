using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleQueryService(IVehicleLiveStateStore liveStore) : IVehicleQueryService
{
    public IReadOnlyList<VehiclePositionDto> GetLatest(string? route = null, string? search = null)
    {
        return liveStore.GetAllLatest()
            .Where(vehicle => VehicleFilter.Matches(vehicle, route, search))
            .Select(VehiclePositionDto.From)
            .ToList();
    }
}
