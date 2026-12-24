namespace VehicleTracker.WebApi.Hubs;

internal sealed record HubMessage(string Event, params object?[] Arguments);
