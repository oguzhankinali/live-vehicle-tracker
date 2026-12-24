using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleReferenceService
{
    Task<VehicleReferenceDto> GetAsync(
        VehicleReferenceRequest request,
        CancellationToken cancellationToken = default);
}
