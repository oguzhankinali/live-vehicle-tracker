namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal sealed record TripLineNode(string Id, TripLineNode.LineId? Line)
{
    internal sealed record LineId(string Id);
}
