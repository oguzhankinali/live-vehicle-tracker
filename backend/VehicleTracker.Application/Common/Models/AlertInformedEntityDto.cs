using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Models;

public sealed record AlertInformedEntityDto(string? RouteId, string? StopId, string? StopName, string? TripId)
{
    public static AlertInformedEntityDto From(AlertInformedEntity entity) =>
        new(entity.RouteId, entity.StopId, StopName: null, entity.TripId);
}
