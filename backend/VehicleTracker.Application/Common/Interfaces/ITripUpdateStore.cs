using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ITripUpdateStore
{
    void ReplaceAll(IReadOnlyList<TripUpdate> updates);

    /// <summary>
    /// Finds the update for one run of a trip. The same trip runs on several days, so an update of
    /// another service date is not returned.
    /// </summary>
    TripUpdate? Find(string tripId, DateOnly serviceDate);
}
