using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IServiceAlertStore
{
    IReadOnlyList<ServiceAlert> GetAll();

    /// <returns>False when the feed has the same content as the stored one.</returns>
    bool TryReplace(ServiceAlertFeedResult feed);
}
