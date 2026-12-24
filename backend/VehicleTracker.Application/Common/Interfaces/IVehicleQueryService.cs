using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleQueryService
{
    IReadOnlyList<VehiclePositionDto> GetLatest();

    Task<IReadOnlyList<VehiclePositionDto>> SearchAsync(
        VehicleSearchRequest request,
        CancellationToken cancellationToken = default);
}
