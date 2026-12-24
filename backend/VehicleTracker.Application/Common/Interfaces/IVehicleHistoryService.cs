using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleHistoryService
{
    Task<PagedResult<VehiclePositionDto>> GetHistoryAsync(
        string vehicleId,
        VehicleHistoryRequest request,
        CancellationToken cancellationToken = default);
}
