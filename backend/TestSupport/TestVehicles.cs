using VehicleTracker.Domain.Entities;

namespace VehicleTracker.TestSupport;

internal static class TestVehicles
{
    public static readonly DateTime Now = new(2026, 11, 16, 12, 0, 0, DateTimeKind.Utc);

    public static VehiclePositionRecord Create(
        string vehicleId = "1001",
        string? routeId = "VKT:Line:54",
        string? label = null,
        string? entityId = null,
        DateTime? observedAt = null) => new()
        {
            FeedEntityId = entityId ?? $"entity-{vehicleId}",
            VehicleId = vehicleId,
            VehicleLabel = label,
            RouteId = routeId,
            Latitude = 59.9,
            Longitude = 10.7,
            Timestamp = observedAt ?? Now,
            ReceivedAtUtc = Now
        };
}
