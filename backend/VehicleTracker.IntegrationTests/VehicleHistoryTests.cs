using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.TestSupport;

namespace VehicleTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class VehicleHistoryTests(TrackerApiFactory api)
{
    private readonly HttpClient _client = api.CreateClient();
    private readonly DateTime _now = DateTime.UtcNow;

    [Fact]
    public async Task PolledPositions_AreStoredOnceAndPagedNewestFirst()
    {
        const string vehicleId = "history-paging";
        var first = TestVehicles.Create(vehicleId, observedAt: _now.AddMinutes(-3));

        await api.PollVehiclesAsync(first);
        await api.PollVehiclesAsync(first);
        await api.PollVehiclesAsync(TestVehicles.Create(vehicleId, observedAt: _now.AddMinutes(-2)));
        await api.PollVehiclesAsync(TestVehicles.Create(vehicleId, observedAt: _now.AddMinutes(-1)));

        var page = await Eventually.GetAsync(
            () => GetHistoryAsync($"{vehicleId}/history?pageSize=2"),
            history => history.GetProperty("totalCount").GetInt32() >= 3);

        Assert.Equal(3, page.GetProperty("totalCount").GetInt32());
        Assert.True(page.GetProperty("hasNextPage").GetBoolean());

        var times = page.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("timestamp").GetDateTime())
            .ToList();
        Assert.Equal(2, times.Count);
        Assert.True(times[0] > times[1]);

        var lastPage = await GetHistoryAsync($"{vehicleId}/history?pageSize=2&page=2");
        Assert.Single(lastPage.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task ExpiredChunks_AreDropped()
    {
        using var scope = api.Services.CreateScope();
        var writer = scope.ServiceProvider.GetRequiredService<IVehiclePositionWriter>();
        var retention = scope.ServiceProvider.GetRequiredService<IVehicleRetentionService>();

        var expired = TestVehicles.Create("retention", entityId: "retention-old", observedAt: _now.AddHours(-5));
        var current = TestVehicles.Create("retention", entityId: "retention-new", observedAt: _now.AddMinutes(-1));
        Assert.Equal(2, await writer.WriteAsync([expired, current]));

        Assert.True(await retention.DropChunksOlderThanAsync(_now.AddHours(-3)) >= 1);

        // The primary key rejects rows that are still there, so only the dropped one is inserted again.
        Assert.Equal(1, await writer.WriteAsync([expired, current]));
    }

    [Theory]
    [InlineData("en", "Page size")]
    [InlineData("tr", "Sayfa")]
    public async Task InvalidQuery_IsRejectedInTheRequestedLanguage(string language, string expectedText)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/vehicles/any/history?pageSize=0");
        request.Headers.AcceptLanguage.ParseAdd(language);

        var response = await _client.SendAsync(request);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Single(problem.GetProperty("codes").EnumerateArray());
        Assert.Contains(
            problem.GetProperty("errors").EnumerateObject().SelectMany(error => error.Value.EnumerateArray()),
            message => message.GetString()!.Contains(expectedText, StringComparison.OrdinalIgnoreCase));
    }

    private Task<JsonElement> GetHistoryAsync(string path) =>
        _client.GetFromJsonAsync<JsonElement>($"/api/vehicles/{path}");
}
