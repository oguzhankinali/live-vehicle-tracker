namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal sealed record EstimatedCallNode(DateTimeOffset AimedArrivalTime, QuayNode? Quay);
