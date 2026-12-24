using System.Net;
using VehicleTracker.TestSupport;

namespace VehicleTracker.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class HealthCheckTests(TrackerApiFactory api)
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task HealthEndpoints_AreHealthyAfterAPoll(string path)
    {
        await api.PollVehiclesAsync(TestVehicles.Create("health", observedAt: DateTime.UtcNow));

        var response = await api.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
