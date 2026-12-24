namespace VehicleTracker.Application.Common.Models;

public sealed record VehicleReferenceRequest(string? StopId = null, string? TripId = null);
