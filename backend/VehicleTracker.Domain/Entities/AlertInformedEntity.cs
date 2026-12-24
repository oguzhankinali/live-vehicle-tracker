namespace VehicleTracker.Domain.Entities;

/// <summary>What an alert applies to. When several fields are set, all of them must match.</summary>
public sealed record AlertInformedEntity(string? RouteId, string? StopId, string? TripId);
