namespace VehicleTracker.Domain.Entities;

/// <summary>Deviation from the timetable at one stop. Negative delays mean the vehicle is early.</summary>
public sealed record StopTimeUpdate(string? StopId, int? DelaySeconds, bool IsSkipped);
