using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IServiceAlertQueryService
{
    IReadOnlyList<ServiceAlertDto> GetActive();
}
