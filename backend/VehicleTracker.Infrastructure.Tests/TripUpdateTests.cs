using TransitRealtime;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;
using VehicleTracker.Infrastructure.Persistence;

using StopTimeEvent = TransitRealtime.TripUpdate.Types.StopTimeEvent;
using TripUpdate = VehicleTracker.Domain.Entities.TripUpdate;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class TripUpdateTests
{
    private static readonly DateOnly Today = new(2026, 12, 24);

    [Theory]
    [InlineData("20261224")]
    [InlineData("2026-12-24")]
    public async Task Feed_AcceptsBothServiceDateFormats(string startDate)
    {
        var update = Assert.Single(await FetchAsync(CreateEntity(startDate)));

        Assert.Equal(Today, update.ServiceDate);
        Assert.Equal([new StopTimeUpdate("NSR:Quay:1", 60, false), new StopTimeUpdate("NSR:Quay:2", 90, false)],
            update.StopTimeUpdates);
    }

    [Fact]
    public async Task Feed_MapsCancelledTrips()
    {
        var entity = CreateEntity("20261224");
        entity.TripUpdate.Trip.ScheduleRelationship = TripDescriptor.Types.ScheduleRelationship.Canceled;

        Assert.True(Assert.Single(await FetchAsync(entity)).IsCancelled);
    }

    [Fact]
    public void Store_FindsOnlyTheRequestedServiceDate()
    {
        var store = new InMemoryTripUpdateStore();
        store.ReplaceAll([Update("trip", Today), Update("undated", null)]);

        Assert.Equal(Today, store.Find("trip", Today)?.ServiceDate);
        Assert.Null(store.Find("trip", Today.AddDays(-1)));
        Assert.NotNull(store.Find("undated", Today));
        Assert.Null(store.Find("unknown", Today));
    }

    private static TripUpdate Update(string tripId, DateOnly? date) => new(tripId, date, false, []);

    private static Task<IReadOnlyList<TripUpdate>> FetchAsync(FeedEntity entity) =>
        new EnturTripUpdateFeedService(
            TestFeeds.CreateClient(entity),
            Microsoft.Extensions.Options.Options.Create(
                new EnturOptions { TripUpdatesUrl = "https://example.test/trips" })).FetchTripUpdatesAsync();

    private static FeedEntity CreateEntity(string startDate)
    {
        var update = new TransitRealtime.TripUpdate
        {
            Trip = new TripDescriptor { TripId = "trip", StartDate = startDate }
        };
        update.StopTimeUpdate.Add(new TransitRealtime.TripUpdate.Types.StopTimeUpdate
        {
            StopId = "NSR:Quay:1",
            Departure = new StopTimeEvent { Delay = 60 }
        });
        update.StopTimeUpdate.Add(new TransitRealtime.TripUpdate.Types.StopTimeUpdate
        {
            StopId = "NSR:Quay:2",
            Arrival = new StopTimeEvent { Delay = 90 },
            Departure = new StopTimeEvent { Delay = 60 }
        });

        return new FeedEntity { Id = "entity", TripUpdate = update };
    }
}
