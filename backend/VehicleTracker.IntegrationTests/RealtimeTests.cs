using System.Text.Json;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.TestSupport;
using VehicleTracker.WebApi.Hubs;

namespace VehicleTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class RealtimeTests(TrackerApiFactory api)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    [Fact]
    public async Task Client_ReceivesSnapshotThenUpdatesThenAlertChanges()
    {
        await api.PollVehiclesAsync(TestVehicles.Create("live-1", observedAt: DateTime.UtcNow));

        var snapshot = new TaskCompletionSource<JsonElement>();
        var updates = new TaskCompletionSource<JsonElement>();
        var alertsChanged = new TaskCompletionSource();

        await using var connection = CreateConnection();
        connection.On<JsonElement>(HubEvents.ReceiveSnapshot, vehicles => snapshot.TrySetResult(vehicles));
        connection.On<JsonElement>(HubEvents.ReceiveUpdates, vehicles => updates.TrySetResult(vehicles));
        connection.On(HubEvents.AlertsChanged, () => alertsChanged.TrySetResult());
        await connection.StartAsync();

        Assert.Contains("live-1", GetVehicleIds(await snapshot.Task.WaitAsync(Timeout)));

        await api.PollVehiclesAsync(TestVehicles.Create("live-2", observedAt: DateTime.UtcNow));
        Assert.Equal(["live-2"], GetVehicleIds(await updates.Task.WaitAsync(Timeout)));

        api.AlertFeed.FetchAlertsAsync(Arg.Any<CancellationToken>())
            .Returns(new ServiceAlertFeedResult([], Guid.NewGuid().ToString()));
        await api.Services.GetRequiredService<IServiceAlertIngestionService>().IngestOnceAsync();
        await alertsChanged.Task.WaitAsync(Timeout);
    }

    private static IEnumerable<string?> GetVehicleIds(JsonElement vehicles) =>
        vehicles.EnumerateArray().Select(vehicle => vehicle.GetProperty("vehicleId").GetString());

    // The in-memory test server has no sockets, so this test uses long polling.
    private HubConnection CreateConnection() => new HubConnectionBuilder()
        .WithUrl(new Uri(api.Server.BaseAddress, VehicleHub.Path), options =>
        {
            options.Transports = HttpTransportType.LongPolling;
            options.HttpMessageHandlerFactory = _ => api.Server.CreateHandler();
        })
        .Build();
}
