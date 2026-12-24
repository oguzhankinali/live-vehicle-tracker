using Google.Protobuf;
using TransitRealtime;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class EnturServiceAlertFeedServiceTests
{
    [Fact]
    public async Task Alert_IsMappedWithItsTranslations()
    {
        var result = await CreateService(TestFeeds.CreateMessage(CreateAlert("alert-1"))).FetchAlertsAsync();

        var alert = Assert.Single(result.Alerts);
        Assert.Equal([new AlertText("Stengt", "no"), new AlertText("Closed", "en"), new AlertText("?", null)], alert.Header);
        Assert.Equal([new AlertInformedEntity("AKT:Line:3002", "NSR:Quay:1", null)], alert.InformedEntities);
        Assert.Null(Assert.Single(alert.ActivePeriods).EndUtc);
        Assert.Null(alert.Url);
    }

    [Fact]
    public async Task ContentHash_IgnoresFeedTimestampAndOrder()
    {
        var first = TestFeeds.CreateMessage(CreateAlert("a"), CreateAlert("b"));
        var second = TestFeeds.CreateMessage(CreateAlert("b"), CreateAlert("a"));
        second.Header.Timestamp = 12345;
        var third = TestFeeds.CreateMessage(CreateAlert("a"));

        var hashes = new List<string>();
        foreach (var message in new[] { first, second, third })
        {
            hashes.Add((await CreateService(message).FetchAlertsAsync()).ContentHash);
        }

        Assert.Equal(hashes[0], hashes[1]);
        Assert.NotEqual(hashes[0], hashes[2]);
    }

    private static EnturServiceAlertFeedService CreateService(FeedMessage message) => new(
        TestFeeds.CreateClient(message.ToByteArray()),
        Microsoft.Extensions.Options.Options.Create(
            new EnturOptions { ServiceAlertsUrl = "https://example.test/alerts" }));

    private static FeedEntity CreateAlert(string id)
    {
        var alert = new Alert { HeaderText = new TranslatedString() };
        alert.HeaderText.Translation.Add(new TranslatedString.Types.Translation { Text = "Stengt ", Language = "no" });
        alert.HeaderText.Translation.Add(new TranslatedString.Types.Translation { Text = "Closed", Language = "EN" });
        alert.HeaderText.Translation.Add(new TranslatedString.Types.Translation { Text = "?", Language = "unspecified" });
#pragma warning disable CS0612
        alert.ActivePeriod.Add(new TimeRange { Start = 1_796_812_380 });
#pragma warning restore CS0612
        alert.InformedEntity.Add(new EntitySelector { RouteId = "AKT:Line:3002", StopId = "NSR:Quay:1" });
        alert.InformedEntity.Add(new EntitySelector { RouteId = "AKT:Line:3002", StopId = "NSR:Quay:1" });

        return new FeedEntity { Id = id, Alert = alert };
    }
}
