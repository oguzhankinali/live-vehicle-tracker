using Google.Protobuf;
using TransitRealtime;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class EnturVehicleFeedServiceTests
{
    private const ulong ObservedAt = 1_798_068_724;

    [Fact]
    public async Task UsableRecords_AreMappedAndTheOthersAreCounted()
    {
        var service = CreateService(TestFeeds.CreateClient(
            CreateEntity("ok", ObservedAt),
            CreateEntity("no-time", timestamp: 0),
            CreateEntity("bad-position", ObservedAt, latitude: 95),
            new FeedEntity { Id = "no-position" }));

        var result = await service.FetchLatestPositionsAsync();

        var record = Assert.Single(result.Records);
        Assert.Equal("ok", record.FeedEntityId);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds((long)ObservedAt).UtcDateTime, record.Timestamp);
        Assert.Null(record.Speed);
        Assert.Null(record.RouteId);
        Assert.Equal(new DateOnly(2026, 12, 23), record.ServiceDate);

        Assert.Equal(1, result.SkippedWithoutTimestamp);
        Assert.Equal(1, result.SkippedInvalidCoordinates);
        Assert.Equal(1, result.SkippedWithoutPosition);
        Assert.Equal(3, result.TotalSkipped);
    }

    [Fact]
    public async Task CorruptPayload_Throws()
    {
        var service = CreateService(TestFeeds.CreateClient("this is not protobuf"u8.ToArray()));

        await Assert.ThrowsAsync<InvalidProtocolBufferException>(() => service.FetchLatestPositionsAsync());
    }

    private static EnturVehicleFeedService CreateService(IGtfsRealtimeClient client) => new(
        client,
        Microsoft.Extensions.Options.Options.Create(
            new EnturOptions { VehiclePositionsUrl = "https://example.test/vehicles" }));

    private static FeedEntity CreateEntity(string id, ulong timestamp, float latitude = 59.9f) => new()
    {
        Id = id,
        Vehicle = new VehiclePosition
        {
            Vehicle = new VehicleDescriptor { Id = $"vehicle-{id}" },
            Trip = new TripDescriptor { TripId = "trip", StartDate = "20261223" },
            Position = new Position { Latitude = latitude, Longitude = 10.7f },
            Timestamp = timestamp
        }
    };
}
