using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class AlertAndTripTests(TrackerApiFactory api)
{
    private readonly HttpClient _client = api.CreateClient();

    [Fact]
    public async Task ActiveAlerts_AreReturnedWithTheirTranslations()
    {
        var alert = new ServiceAlert(
            "alert-1",
            [],
            [new AlertInformedEntity("AKT:Line:3002", null, null)],
            [new AlertText("Stengt", "no"), new AlertText("Closed", "en")],
            [],
            null);
        api.AlertFeed.FetchAlertsAsync(Arg.Any<CancellationToken>())
            .Returns(new ServiceAlertFeedResult([alert], Guid.NewGuid().ToString()));
        await api.Services.GetRequiredService<IServiceAlertIngestionService>().IngestOnceAsync();

        var alerts = await _client.GetFromJsonAsync<List<ServiceAlertDto>>("/api/alerts");

        var result = Assert.Single(alerts!);
        Assert.Equal("Closed", result.Header[1].Text);
        Assert.Equal("AKT:Line:3002", Assert.Single(result.InformedEntities).RouteId);
    }

    [Fact]
    public async Task TripProgress_CombinesDelayAndTimetable()
    {
        // A trip that started yesterday and is still running after midnight.
        var serviceDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);
        var plannedArrival = DateTime.UtcNow.AddMinutes(10);
        api.TripFeed.FetchTripUpdatesAsync(Arg.Any<CancellationToken>())
            .Returns([new TripUpdate("trip:1", serviceDate, false, [new StopTimeUpdate("stop", 120, false)])]);
        api.ReferenceProvider
            .GetPlannedCallsAsync("trip:1", serviceDate, Arg.Any<CancellationToken>())
            .Returns([new PlannedCall("stop", "Jernbanetorget", plannedArrival)]);
        await api.Services.GetRequiredService<ITripUpdateIngestionService>().IngestOnceAsync();

        var progress = await _client.GetFromJsonAsync<TripProgressDto>(
            $"/api/trips/trip:1/progress?serviceDate={serviceDate:yyyy-MM-dd}");

        Assert.Equal(120, progress!.DelaySeconds);
        var stop = Assert.Single(progress.UpcomingStops);
        Assert.Equal("Jernbanetorget", stop.StopName);
        Assert.Equal(plannedArrival.AddMinutes(2), stop.EstimatedArrivalUtc);

        var todaysRun = await _client.GetAsync("/api/trips/trip:1/progress");
        Assert.Equal(HttpStatusCode.NotFound, todaysRun.StatusCode);
    }

    [Fact]
    public async Task Lines_AreServedUntilEnturIsUnavailable()
    {
        var line = new LineDto("ATB:Line:2_13", "13", "Lerkendal - Havstad", "bus", "AtB", "Tide");
        api.ReferenceProvider.GetLinesAsync(Arg.Any<CancellationToken>()).Returns(
            new Dictionary<string, LineDto> { [line.Id] = line },
            (IReadOnlyDictionary<string, LineDto>?)null);

        Assert.Equal([line], await _client.GetFromJsonAsync<List<LineDto>>("/api/lines"));

        var unavailable = await _client.GetAsync("/api/lines");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, unavailable.StatusCode);
    }

    [Fact]
    public async Task TripWithoutRealtimeData_IsNotFound()
    {
        var response = await _client.GetAsync("/api/trips/unknown/progress");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
