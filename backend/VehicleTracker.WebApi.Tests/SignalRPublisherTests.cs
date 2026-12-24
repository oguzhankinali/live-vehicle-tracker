using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.TestSupport;
using VehicleTracker.WebApi.Hubs;

namespace VehicleTracker.WebApi.Tests;

public sealed class SignalRPublisherTests
{
    private const int BatchCount = 81;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private readonly IHubContext<VehicleHub> _hub = Substitute.For<IHubContext<VehicleHub>>();
    private readonly SignalRPublisher _publisher;

    public SignalRPublisherTests()
    {
        _publisher = new SignalRPublisher(
            _hub,
            Substitute.For<IVehicleQueryService>(),
            NullLogger<SignalRPublisher>.Instance);
    }

    [Fact]
    public async Task BlockedClient_DoesNotDelayOthersAndRecoversWithASnapshot()
    {
        var unblock = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var snapshotSent = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var fastClientDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var delivered = new SemaphoreSlim(0);
        var fastUpdates = 0;

        AddClient("slow", message =>
        {
            if (message == HubEvents.ReceiveSnapshot)
            {
                snapshotSent.TrySetResult();
                return Task.CompletedTask;
            }

            return unblock.Task;
        });

        AddClient("fast", _ =>
        {
            if (Interlocked.Increment(ref fastUpdates) == BatchCount)
            {
                fastClientDone.TrySetResult();
            }

            delivered.Release();
            return Task.CompletedTask;
        });

        for (var i = 0; i < BatchCount; i++)
        {
            _publisher.PublishUpdates([TestVehicles.Create()]);
            Assert.True(await delivered.WaitAsync(Timeout));
        }

        await fastClientDone.Task.WaitAsync(Timeout);
        Assert.False(snapshotSent.Task.IsCompleted);

        unblock.SetResult();
        await snapshotSent.Task.WaitAsync(Timeout);
    }

    [Fact]
    public void EmptyUpdate_IsNotSent()
    {
        var sent = 0;
        AddClient("client", _ =>
        {
            Interlocked.Increment(ref sent);
            return Task.CompletedTask;
        });

        _publisher.PublishUpdates([]);
        _publisher.RemoveClient("client");

        Assert.Equal(0, sent);
    }

    private void AddClient(string connectionId, Func<string, Task> onMessage)
    {
        var proxy = Substitute.For<ISingleClientProxy>();
        proxy.SendCoreAsync(default!, default!, default)
            .ReturnsForAnyArgs(call => onMessage(call.ArgAt<string>(0)));

        _hub.Clients.Client(connectionId).Returns(proxy);
        _publisher.AddClient(connectionId);
    }
}
