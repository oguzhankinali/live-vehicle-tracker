namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal sealed record EstimatedCallsNode(IReadOnlyList<EstimatedCallNode>? EstimatedCalls);
