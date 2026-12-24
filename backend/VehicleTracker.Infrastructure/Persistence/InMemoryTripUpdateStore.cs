using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Persistence;

public sealed class InMemoryTripUpdateStore : ITripUpdateStore
{
    // Replaced as a whole, so readers always see one complete snapshot.
    private volatile ILookup<(string TripId, DateOnly? ServiceDate), TripUpdate> _updates = CreateLookup([]);

    public void ReplaceAll(IReadOnlyList<TripUpdate> updates) => _updates = CreateLookup(updates);

    public TripUpdate? Find(string tripId, DateOnly serviceDate)
    {
        var updates = _updates;

        return updates[(tripId, serviceDate)].FirstOrDefault() ?? updates[(tripId, null)].FirstOrDefault();
    }

    private static ILookup<(string, DateOnly?), TripUpdate> CreateLookup(IEnumerable<TripUpdate> updates) =>
        updates.ToLookup(update => (update.TripId, update.ServiceDate));
}
