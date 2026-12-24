using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class EnturTransitReferenceProviderTests
{
    private const string LineJson = """
        {"data":{"line":{"id":"VKT:Line:54","publicCode":"54","name":"Kaldnes-Tønsberg-Skallev",
        "transportMode":"bus","operator":{"name":"Tide avd. Vestfold"}}}}
        """;

    private const string TripJson = """
        {"data":{"serviceJourney":{"id":"FIN:ServiceJourney:5726","publicCode":null,"passingTimes":[
        {"quay":{"name":"Øksfjord ferjekai"},"destinationDisplay":{"frontText":"Hasvik"}},
        {"quay":{"name":"Hasvik ferjekai"},"destinationDisplay":null}]}}}
        """;

    private string _json = LineJson;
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

        _provider = new EnturTransitReferenceProvider(client, new MemoryCache(new MemoryCacheOptions()));
    }

    [Fact]
    public async Task Line_IsMappedAndCached()
    {
        var first = await _provider.GetLineAsync("VKT:Line:54");
        var second = await _provider.GetLineAsync("VKT:Line:54");

        Assert.Equal(
            new LineReferenceDto("VKT:Line:54", "54", "Kaldnes-Tønsberg-Skallev", "bus", "Tide avd. Vestfold"),
            first);
        Assert.Same(first, second);
        Assert.Contains("VKT:Line:54", Assert.Single(_handler.RequestBodies));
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
    [InlineData("""{"data":{"line":null}}""")]
    [InlineData("""{"errors":[{"message":"bad query"}]}""")]
    [InlineData("not json")]
    public async Task UnusableAnswer_ReturnsNull(string json)
    {
        _json = json;

        Assert.Null(await _provider.GetLineAsync("VKT:Line:54"));
    }

    [Fact]
    public async Task Outage_IsNotCached()
    {
        _handler.StatusCode = HttpStatusCode.ServiceUnavailable;
        Assert.Null(await _provider.GetLineAsync("VKT:Line:54"));

        _handler.StatusCode = HttpStatusCode.OK;
        Assert.NotNull(await _provider.GetLineAsync("VKT:Line:54"));
    }
}
