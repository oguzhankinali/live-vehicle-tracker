namespace VehicleTracker.Application.Common.Models;

public sealed record TripProgressDto(
    string TripId,
    bool IsCancelled,
    int? DelaySeconds,
    IReadOnlyList<UpcomingStopDto> UpcomingStops);
