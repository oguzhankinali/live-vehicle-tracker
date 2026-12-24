namespace VehicleTracker.Application.Common.Models;

/// <summary>A stop of a trip with its timetable arrival on one service date.</summary>
public sealed record PlannedCall(string StopId, string? StopName, DateTime ArrivalUtc);
