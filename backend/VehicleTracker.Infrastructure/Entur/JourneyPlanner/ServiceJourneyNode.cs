namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal sealed record ServiceJourneyNode(
    string Id,
    string? PublicCode,
    IReadOnlyList<PassingTimeNode>? PassingTimes);
