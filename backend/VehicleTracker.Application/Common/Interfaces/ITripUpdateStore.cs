using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ITripUpdateStore
{
    void ReplaceAll(IReadOnlyList<TripUpdate> updates);

    /// <summary>
    /// Finds the update of a trip. The feed can hold the same trip for two service dates; the
    /// latest one that is not after <paramref name="today"/> is preferred.
    /// </summary>
    TripUpdate? Find(string tripId, DateOnly today);
}
