namespace VehicleTracker.WebApi.Hubs;

/// <summary>Event names the web client subscribes to (shared/realtime/hubEvents.ts).</summary>
public static class HubEvents
{
    public const string ReceiveSnapshot = "ReceiveSnapshot";
    public const string ReceiveUpdates = "ReceiveUpdates";
    public const string AlertsChanged = "AlertsChanged";
}
