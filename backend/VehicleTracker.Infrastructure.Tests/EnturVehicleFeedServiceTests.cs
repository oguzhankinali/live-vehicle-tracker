using Google.Protobuf;
using TransitRealtime;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class EnturVehicleFeedServiceTests
{
    private const ulong ObservedAt = 1_798_068_724;

    [Fact]
    public async Task UsableRecords_AreMappedAndTheOthersAreCounted()
    {
        var result = await FetchAsync(
            CreateEntity("ok", ObservedAt),
            CreateEntity("no-time", timestamp: 0),
            CreateEntity("bad-position", ObservedAt, latitude: 95),
            new FeedEntity { Id = "no-position" });

        var record = Assert.Single(result.Records);
        Assert.Equal("ok", record.FeedEntityId);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds((long)ObservedAt).UtcDateTime, record.Timestamp);
        Assert.Null(record.Speed);
        Assert.Null(record.RouteId);

        Assert.Equal(1, result.SkippedWithoutTimestamp);
        Assert.Equal(1, result.SkippedInvalidCoordinates);
        Assert.Equal(1, result.SkippedWithoutPosition);
        Assert.Equal(3, result.TotalSkipped);
    }

    [Fact]
    public async Task CorruptPayload_Throws()
    {
        await Assert.ThrowsAsync<InvalidProtocolBufferException>(
            () => CreateService("this is not protobuf"u8.ToArray()).FetchLatestPositionsAsync());
    }

    private static Task<Application.Common.Models.VehicleFeedResult> FetchAsync(params FeedEntity[] entities)
    {
        var message = new FeedMessage { Header = new FeedHeader { GtfsRealtimeVersion = "2.0" } };
        message.Entity.AddRange(entities);

        return CreateService(message.ToByteArray()).FetchLatestPositionsAsync();
    }

    private static EnturVehicleFeedService CreateService(byte[] payload)
    {
        var handler = new StubHttpMessageHandler(_ => new ByteArrayContent(payload));

        return new EnturVehicleFeedService(
            new GtfsRealtimeClient(new HttpClient(handler), new FixedTimeProvider(TestVehicles.Now)),
            Microsoft.Extensions.Options.Options.Create(
                new EnturOptions { VehiclePositionsUrl = "https://example.test/vehicles" }));
    }

    private static FeedEntity CreateEntity(string id, ulong timestamp, float latitude = 59.9f) => new()
    {
        Id = id,
        Vehicle = new VehiclePosition
        {
            Vehicle = new VehicleDescriptor { Id = $"vehicle-{id}" },
            Position = new Position { Latitude = latitude, Longitude = 10.7f },
            Timestamp = timestamp
        }
    };
}
