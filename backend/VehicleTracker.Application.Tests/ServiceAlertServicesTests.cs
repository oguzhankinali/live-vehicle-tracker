using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using VehicleTracker.Application.Alerts;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class ServiceAlertServicesTests
{
    private static readonly DateTime Now = TestVehicles.Now;

    private readonly IServiceAlertStore _store = Substitute.For<IServiceAlertStore>();

    [Fact]
    public void OnlyAlertsActiveNow_AreReturnedNewestFirst()
    {
        _store.GetAll().Returns(
        [
            Alert("always"),
            Alert("old", new AlertPeriod(Now.AddDays(-9), null)),
            Alert("new", new AlertPeriod(Now.AddDays(-20), Now.AddDays(-10)), new AlertPeriod(Now.AddHours(-1), Now.AddHours(1))),
            Alert("expired", new AlertPeriod(null, Now.AddSeconds(-1))),
            Alert("no-text") with { Header = [] },
            Alert("planned", new AlertPeriod(Now.AddHours(1), null))
        ]);

        var result = new ServiceAlertQueryService(_store, new FixedTimeProvider(Now)).GetActive();

        Assert.Equal(["new", "old", "always"], result.Select(alert => alert.Id));
        Assert.Equal(Now.AddHours(1), result[0].EndsAtUtc);
    }

    [Fact]
    public void SameMessageForSeveralLines_IsReturnedOnce()
    {
        var lineA = new AlertInformedEntity("line:a", null, null);
        var lineB = new AlertInformedEntity("line:b", null, null);
        _store.GetAll().Returns(
        [
            Alert("part-1") with { Header = [new AlertText("Delay", "en")], InformedEntities = [lineA] },
            Alert("part-2") with { Header = [new AlertText("Delay", "en")], InformedEntities = [lineA, lineB] },
            Alert("other")
        ]);

        var result = new ServiceAlertQueryService(_store, new FixedTimeProvider(Now)).GetActive();

        Assert.Equal(["part-1", "other"], result.Select(alert => alert.Id));
        Assert.Equal(["line:a", "line:b"], result[0].InformedEntities.Select(entity => entity.RouteId));
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public async Task Clients_AreNotifiedOnlyWhenAlertsChange(bool changed, int expectedNotifications)
    {
        var feed = Substitute.For<IServiceAlertFeedService>();
        var publisher = Substitute.For<IServiceAlertPublisher>();
        var result = new ServiceAlertFeedResult([], "hash");
        feed.FetchAlertsAsync(Arg.Any<CancellationToken>()).Returns(result);
        _store.TryReplace(result).Returns(changed);

        await new ServiceAlertIngestionService(
            feed, _store, publisher, NullLogger<ServiceAlertIngestionService>.Instance).IngestOnceAsync();

        publisher.Received(expectedNotifications).PublishAlertsChanged();
    }

    private static ServiceAlert Alert(string id, params AlertPeriod[] periods) =>
        new(id, periods, [], [new AlertText($"Header of {id}", null)], [], null);
}
