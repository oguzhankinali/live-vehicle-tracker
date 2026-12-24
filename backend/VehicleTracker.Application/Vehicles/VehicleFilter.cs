using VehicleTracker.Application.Common.Extensions;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Vehicles;

/// <summary>
/// The web client applies the same rules to live updates in features/vehicles/lib/matchesFilter.ts;
/// both test suites cover the same cases.
/// </summary>
public static class VehicleFilter
{
    /// <summary>Vehicle numbers are long: shorter terms would match nearly all of them.</summary>
    public const int MinVehicleNumberTermLength = 3;

    /// <param name="line">The line of the vehicle, or null when it is unknown.</param>
    /// <param name="route">A line identifier ("VKT:Line:54") or a line number ("54").</param>
    /// <param name="search">Words that all have to match the line number, line name, authority or vehicle number.</param>
    public static bool Matches(VehiclePositionRecord vehicle, LineDto? line, string? route, string? search) =>
        MatchesRoute(vehicle, line, route) && MatchesSearch(vehicle, line, search);

    private static bool MatchesRoute(VehiclePositionRecord vehicle, LineDto? line, string? route) =>
        string.IsNullOrWhiteSpace(route)
        || IsSame(vehicle.RouteId, route)
        || IsSame(line?.PublicCode, route);

    private static bool MatchesSearch(VehiclePositionRecord vehicle, LineDto? line, string? search) =>
        (search ?? string.Empty)
            .ToSearchText()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .All(word => MatchesWord(vehicle, line, word));

    private static bool MatchesWord(VehiclePositionRecord vehicle, LineDto? line, string word) =>
        line?.PublicCode?.ToSearchText().StartsWith(word, StringComparison.Ordinal) == true
        || Contains(line?.Name, word)
        || Contains(line?.Authority, word)
        || (word.Length >= MinVehicleNumberTermLength
            && (Contains(vehicle.VehicleId, word) || Contains(vehicle.VehicleLabel, word)));

    private static bool IsSame(string? value, string term) =>
        string.Equals(value, term.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool Contains(string? value, string word) =>
        value?.ToSearchText().Contains(word, StringComparison.Ordinal) == true;
}
