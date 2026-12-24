using Microsoft.AspNetCore.SignalR;
using VehicleTracker.Application.Common.Interfaces;

namespace VehicleTracker.WebApi.Hubs;

public sealed class VehicleHub(
    IVehicleQueryService vehicles,
    ISystemMetricsService metrics,
    IHubClientRegistry clients) : Hub
{
    public const string Path = "/hubs/vehicles";

    public override async Task OnConnectedAsync()
    {
        metrics.IncrementConnectedClients();

        // Registered before the snapshot is read, so no update can fall between the two.
        clients.AddClient(Context.ConnectionId);

        await Clients.Caller.SendAsync(HubEvents.ReceiveSnapshot, vehicles.GetLatest());
        await base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        metrics.DecrementConnectedClients();
        clients.RemoveClient(Context.ConnectionId);

        return base.OnDisconnectedAsync(exception);
    }
}
