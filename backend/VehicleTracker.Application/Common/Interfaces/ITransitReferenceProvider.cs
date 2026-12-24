using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Common.Interfaces;

/// <summary>
/// Looks up timetable data and names. The realtime feeds only carry identifiers. Returns null when
/// something is unknown or unavailable.
/// </summary>
public interface ITransitReferenceProvider
{
    /// <summary>Every line in the timetable, by identifier.</summary>
    Task<IReadOnlyDictionary<string, LineDto>?> GetLinesAsync(CancellationToken cancellationToken = default);

    /// <summary>Names of quays and stop places. Unknown stops are left out.</summary>
    Task<IReadOnlyDictionary<string, string>> GetStopNamesAsync(
        IReadOnlyCollection<string> stopIds,
        CancellationToken cancellationToken = default);

    /// <summary>The line identifier of each trip. Unknown trips are left out.</summary>
    Task<IReadOnlyDictionary<string, string>> GetTripLineIdsAsync(
        IReadOnlyCollection<string> tripIds,
        CancellationToken cancellationToken = default);

    Task<TripReferenceDto?> GetTripAsync(string tripId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlannedCall>?> GetPlannedCallsAsync(
        string tripId,
        DateOnly serviceDate,
        CancellationToken cancellationToken = default);
}
