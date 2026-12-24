using System.Net;

namespace VehicleTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class RequestProtectionTests(TrackerApiFactory api)
{
    [Theory]
    [InlineData(100, HttpStatusCode.OK)]
    [InlineData(101, HttpStatusCode.BadRequest)]
    public async Task SearchTerm_HasAMaximumLength(int length, HttpStatusCode expected)
    {
        var response = await api.CreateClient().GetAsync($"/api/vehicles/latest?search={new string('a', length)}");

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task TooManyRequests_AreRejected()
    {
        await using var limitedApi = api.WithWebHostBuilder(builder =>
            builder.UseSetting("RateLimiting:RequestsPerMinute", "1"));
        var client = limitedApi.CreateClient();

        var first = await client.GetAsync("/api/system/status");
        var second = await client.GetAsync("/api/system/status");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
    }

    [Fact]
    public async Task InvalidRequestLimit_StopsTheApplicationAtStartup()
    {
        await using var invalidApi = api.WithWebHostBuilder(builder =>
            builder.UseSetting("RateLimiting:RequestsPerMinute", "0"));

        Assert.Throws<InvalidOperationException>(() => invalidApi.CreateClient());
    }
}
