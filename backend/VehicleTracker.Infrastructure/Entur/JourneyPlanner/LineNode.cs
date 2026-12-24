namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal sealed record LineNode(
    string Id,
    string? PublicCode,
    string? Name,
    string? TransportMode,
    NamedNode? Authority,
    NamedNode? Operator);
