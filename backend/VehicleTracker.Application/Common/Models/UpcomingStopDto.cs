namespace VehicleTracker.Application.Common.Models;

public sealed record UpcomingStopDto(
    string StopId,
    string? StopName,
    DateTime PlannedArrivalUtc,
    DateTime EstimatedArrivalUtc,
    int DelaySeconds,
    bool IsSkipped);
