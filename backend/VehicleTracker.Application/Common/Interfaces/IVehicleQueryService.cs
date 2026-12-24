using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleQueryService
{
    IReadOnlyList<VehiclePositionDto> GetLatest();

    /// <summary>Both terms are optional, see VehicleFilter for the rules.</summary>
    Task<IReadOnlyList<VehiclePositionDto>> SearchAsync(
        string? route,
        string? search,
        CancellationToken cancellationToken = default);
}
