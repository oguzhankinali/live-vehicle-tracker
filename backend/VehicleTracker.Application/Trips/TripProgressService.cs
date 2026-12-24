using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Trips;

public sealed class TripProgressService(
    ITripUpdateStore store,
    ITransitReferenceProvider referenceProvider,
    TimeProvider timeProvider) : ITripProgressService
{
    public async Task<TripProgressDto?> GetAsync(
        string tripId,
        DateOnly? serviceDate,
        CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var date = serviceDate ?? DateOnly.FromDateTime(now);

        if (store.Find(tripId, date) is not { } update)
        {
            return null;
        }

        var calls = await referenceProvider.GetPlannedCallsAsync(tripId, date, cancellationToken);

        return TripProgressCalculator.Calculate(update, calls ?? [], now);
    }
}
