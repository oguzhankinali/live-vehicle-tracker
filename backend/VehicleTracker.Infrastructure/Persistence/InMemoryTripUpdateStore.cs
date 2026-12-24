using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Persistence;

public sealed class InMemoryTripUpdateStore : ITripUpdateStore
{
    // Replaced as a whole, so readers always see one complete snapshot.
    private volatile ILookup<string, TripUpdate> _updatesByTrip = CreateLookup([]);

    public void ReplaceAll(IReadOnlyList<TripUpdate> updates) => _updatesByTrip = CreateLookup(updates);

    public TripUpdate? Find(string tripId, DateOnly today)
    {
        var candidates = _updatesByTrip[tripId].OrderByDescending(update => update.ServiceDate).ToList();

        return candidates.Find(update => update.ServiceDate is null || update.ServiceDate <= today)
            ?? candidates.LastOrDefault();
    }

    private static ILookup<string, TripUpdate> CreateLookup(IEnumerable<TripUpdate> updates) =>
        updates.ToLookup(update => update.TripId, StringComparer.Ordinal);
}
