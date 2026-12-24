using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Vehicles;

/// <summary>
/// Case-insensitive partial match on both fields. The web client applies the same rule to live
/// updates in features/vehicles/lib/matchesFilter.ts; both test suites cover the same cases.
/// </summary>
public static class VehicleFilter
{
    public static bool Matches(VehiclePositionRecord vehicle, string? route, string? search)
    {
        return (IsBlank(route) || Contains(vehicle.RouteId, route))
            && (IsBlank(search)
                || Contains(vehicle.VehicleId, search)
                || Contains(vehicle.VehicleLabel, search)
                || Contains(vehicle.RouteId, search));
    }

    private static bool IsBlank(string? value) => string.IsNullOrWhiteSpace(value);

    private static bool Contains(string? value, string? term) =>
        value?.Contains(term!.Trim(), StringComparison.OrdinalIgnoreCase) == true;
}
