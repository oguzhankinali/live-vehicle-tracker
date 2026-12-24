namespace VehicleTracker.Domain.Entities;

public sealed record TripUpdate(
    string TripId,
    DateOnly? ServiceDate,
    bool IsCancelled,
    IReadOnlyList<StopTimeUpdate> StopTimeUpdates);
