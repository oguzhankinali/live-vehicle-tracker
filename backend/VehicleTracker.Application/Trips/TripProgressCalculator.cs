using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Trips;

/// <summary>
/// The Entur trip update feed only carries delays, never arrival times. Estimates are therefore
/// the timetable arrival plus the delay reported for that stop.
/// </summary>
public static class TripProgressCalculator
{
    public const int MaxUpcomingStops = 5;

    public static TripProgressDto Calculate(
        TripUpdate update,
        IReadOnlyList<PlannedCall> calls,
        DateTime nowUtc)
    {
        if (update.IsCancelled)
        {
            return new TripProgressDto(update.TripId, IsCancelled: true, DelaySeconds: null, UpcomingStops: []);
        }

        var stops = EstimateStops(update.StopTimeUpdates, calls);
        var upcoming = stops
            .Where(stop => stop.EstimatedArrivalUtc >= nowUtc)
            .Take(MaxUpcomingStops)
            .ToList();

        var current = upcoming.FirstOrDefault() ?? stops.LastOrDefault();

        return new TripProgressDto(update.TripId, IsCancelled: false, current?.DelaySeconds, upcoming);
    }

    private static List<UpcomingStopDto> EstimateStops(
        IReadOnlyList<StopTimeUpdate> updates,
        IReadOnlyList<PlannedCall> calls)
    {
        var stops = new List<UpcomingStopDto>(calls.Count);
        var nextUpdate = 0;
        var delaySeconds = 0;

        foreach (var call in calls)
        {
            // Both lists are in travel order. Searching onwards also handles a trip that visits a stop twice.
            var index = FindIndex(updates, call.StopId, nextUpdate);
            var update = index < 0 ? null : updates[index];

            if (update is not null)
            {
                nextUpdate = index + 1;
                delaySeconds = update.DelaySeconds ?? delaySeconds;
            }

            // Without an update of its own a stop inherits the last known delay (GTFS-Realtime rule).
            stops.Add(new UpcomingStopDto(
                call.StopId,
                call.StopName,
                call.ArrivalUtc,
                call.ArrivalUtc.AddSeconds(delaySeconds),
                delaySeconds,
                update?.IsSkipped ?? false));
        }

        return stops;
    }

    private static int FindIndex(IReadOnlyList<StopTimeUpdate> updates, string stopId, int start)
    {
        for (var i = start; i < updates.Count; i++)
        {
            if (updates[i].StopId == stopId)
            {
                return i;
            }
        }

        return -1;
    }
}
