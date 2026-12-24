using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IServiceAlertQueryService
{
    Task<IReadOnlyList<ServiceAlertDto>> GetActiveAsync(CancellationToken cancellationToken = default);
}
