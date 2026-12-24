using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.WebApi.Hubs;

public sealed class SignalRPublisher(
    IHubContext<VehicleHub> hubContext,
    IVehicleQueryService vehicles,
    ILogger<SignalRPublisher> logger) : IVehiclePublisher, IServiceAlertPublisher, IHubClientRegistry
{
    private readonly ConcurrentDictionary<string, ClientMessageQueue> _clients = new();

    public void AddClient(string connectionId)
    {
        var queue = new ClientMessageQueue();

        if (_clients.TryAdd(connectionId, queue))
        {
            _ = DeliverAsync(connectionId, queue);
        }
    }

    public void RemoveClient(string connectionId)
    {
        if (_clients.TryRemove(connectionId, out var queue))
        {
            queue.Complete();
        }
    }

    public void PublishUpdates(IReadOnlyList<VehiclePositionRecord> updates)
    {
        if (updates.Count > 0)
        {
            Broadcast(new HubMessage(HubEvents.ReceiveUpdates, updates.Select(VehiclePositionDto.From).ToList()));
        }
    }

    public void PublishAlertsChanged() => Broadcast(new HubMessage(HubEvents.AlertsChanged));

    private void Broadcast(HubMessage message)
    {
        foreach (var queue in _clients.Values)
        {
            queue.Enqueue(message);
        }
    }

    private async Task DeliverAsync(string connectionId, ClientMessageQueue queue)
    {
        var client = hubContext.Clients.Client(connectionId);

        try
        {
            await foreach (var message in queue.ReadAllAsync())
            {
                if (queue.TryBeginResync())
                {
                    logger.LogWarning("Client {ConnectionId} fell behind; sending a fresh snapshot.", connectionId);
                    await client.SendAsync(HubEvents.ReceiveSnapshot, vehicles.GetLatest());
                    await client.SendAsync(HubEvents.AlertsChanged);
                }
                else
                {
                    await client.SendCoreAsync(message.Event, message.Arguments);
                }
            }
        }
        catch (Exception exception)
        {
            logger.LogDebug(exception, "Delivery to client {ConnectionId} ended.", connectionId);
        }
    }
}
