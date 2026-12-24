namespace VehicleTracker.Application.Common.Models;

/// <param name="PublicCode">The number on the vehicle, e.g. "13". Unique within one operator area only.</param>
/// <param name="Name">Null when the timetable has no name besides the number.</param>
/// <param name="Authority">The brand passengers know, e.g. "AtB".</param>
/// <param name="Operator">The company that drives the line on behalf of the authority.</param>
public sealed record LineDto(
    string Id,
    string? PublicCode,
    string? Name,
    string? TransportMode,
    string? Authority,
    string? Operator);
