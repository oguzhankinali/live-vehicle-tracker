namespace VehicleTracker.Application.Common.Models;

public sealed record VehicleReferenceRequest(
    string? RouteId = null,
    string? StopId = null,
    string? TripId = null);
