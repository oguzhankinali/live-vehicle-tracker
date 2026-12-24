using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class EnturTransitReferenceProviderTests
{
    private const string LinesJson = """
        {"data":{"lines":[
        {"id":"VKT:Line:54","publicCode":"54","name":"Kaldnes-Skallev","transportMode":"bus",
        "authority":{"name":"VKT"},"operator":{"name":"Tide avd. Vestfold"}},
        {"id":"KOL:Line:8_100","publicCode":"100","name":"100","transportMode":"bus","authority":null,"operator":null}]}}
        """;

    private const string TripJson = """
        {"data":{"serviceJourney":{"id":"FIN:ServiceJourney:5726","publicCode":null,"passingTimes":[
        {"quay":{"name":"Øksfjord ferjekai"},"destinationDisplay":{"frontText":"Hasvik"}},
        {"quay":{"name":"Hasvik ferjekai"},"destinationDisplay":null}]}}}
        """;

    private string _json = LinesJson;
    private readonly StubHttpMessageHandler _handler;
    private readonly EnturTransitReferenceProvider _provider;

    public EnturTransitReferenceProviderTests()
    {
        _handler = new StubHttpMessageHandler(_ => new StringContent(_json));

        var client = new JourneyPlannerClient(
            new HttpClient(_handler),
            Microsoft.Extensions.Options.Options.Create(
                new EnturOptions { JourneyPlannerUrl = "https://example.test/graphql" }),
            NullLogger<JourneyPlannerClient>.Instance);

        _provider = new EnturTransitReferenceProvider(client, new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }));
    }

    [Fact]
    public async Task Lines_AreMappedAndCached()
    {
        var first = await _provider.GetLinesAsync();
        var second = await _provider.GetLinesAsync();

        Assert.Equal(
            new LineDto("VKT:Line:54", "54", "Kaldnes-Skallev", "bus", "VKT", "Tide avd. Vestfold"),
            first!["VKT:Line:54"]);
        Assert.Equal(new LineDto("KOL:Line:8_100", "100", null, "bus", null, null), first["KOL:Line:8_100"]);
        Assert.Same(first, second);
        Assert.Single(_handler.RequestBodies);
    }

    [Fact]
    public async Task StopNames_AreFetchedTogetherAndUnknownStopsOnlyOnce()
    {
        _json = """
            {"data":{"quays":[{"id":"NSR:Quay:1","name":"Moa"},null],
            "stopPlaces":[{"id":"NSR:StopPlace:3","name":"Halden stasjon"}]}}
            """;
        string[] ids = ["NSR:Quay:1", "NSR:Quay:2", "NSR:StopPlace:3"];

        await _provider.GetStopNamesAsync(ids);
        var names = await _provider.GetStopNamesAsync(ids);

        Assert.Equal(2, names.Count);
        Assert.Equal("Moa", names["NSR:Quay:1"]);
        Assert.Equal("Halden stasjon", names["NSR:StopPlace:3"]);
        Assert.Single(_handler.RequestBodies);
    }

    [Fact]
    public async Task LinesOfTrips_AreFetchedTogetherAndUnknownTripsOnlyOnce()
    {
        _json = """
            {"data":{"trip0":{"id":"ATB:ServiceJourney:1","line":{"id":"ATB:Line:2_13"}},"trip1":null}}
            """;
        string[] ids = ["ATB:ServiceJourney:1", "ATB:ServiceJourney:2"];

        await _provider.GetTripLineIdsAsync(ids);
        var lineIds = await _provider.GetTripLineIdsAsync(ids);

        Assert.Equal(new KeyValuePair<string, string>(ids[0], "ATB:Line:2_13"), Assert.Single(lineIds));
        var request = Assert.Single(_handler.RequestBodies);
        Assert.Contains("trip1: serviceJourney(id: $id1)", request);
        Assert.Contains("\"id1\":\"ATB:ServiceJourney:2\"", request);
    }

    [Fact]
    public async Task Trip_UsesFirstStopAndDestinationDisplay()
    {
        _json = TripJson;

        var trip = await _provider.GetTripAsync("FIN:ServiceJourney:5726");

        Assert.Equal(
            new TripReferenceDto("FIN:ServiceJourney:5726", null, "Øksfjord ferjekai", "Hasvik"),
            trip);
    }

    [Theory]
    [InlineData("""{"data":null}""")]
    [InlineData("""{"errors":[{"message":"bad query"}]}""")]
    [InlineData("not json")]
    public async Task UnusableAnswer_ReturnsNull(string json)
    {
        _json = json;

        Assert.Null(await _provider.GetLinesAsync());
        Assert.Empty(await _provider.GetStopNamesAsync(["NSR:Quay:1"]));
    }

    [Fact]
    public async Task Outage_IsNotCached()
    {
        _handler.StatusCode = HttpStatusCode.ServiceUnavailable;
        Assert.Null(await _provider.GetLinesAsync());

        _handler.StatusCode = HttpStatusCode.OK;
        Assert.NotNull(await _provider.GetLinesAsync());
    }
}
