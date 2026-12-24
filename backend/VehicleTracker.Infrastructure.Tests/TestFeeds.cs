using Google.Protobuf;
using TransitRealtime;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Infrastructure.Tests;

internal static class TestFeeds
{
    public static FeedMessage CreateMessage(params FeedEntity[] entities)
    {
        var message = new FeedMessage { Header = new FeedHeader { GtfsRealtimeVersion = "2.0" } };
        message.Entity.AddRange(entities);

        return message;
    }

    /// <summary>A real client that receives the given bytes over a stubbed connection.</summary>
    public static GtfsRealtimeClient CreateClient(byte[] payload) => new(
        new HttpClient(new StubHttpMessageHandler(_ => new ByteArrayContent(payload))),
        new FixedTimeProvider(TestVehicles.Now));

    public static GtfsRealtimeClient CreateClient(params FeedEntity[] entities) =>
        CreateClient(CreateMessage(entities).ToByteArray());
}
