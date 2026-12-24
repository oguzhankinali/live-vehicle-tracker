using TransitRealtime;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class GtfsRealtimeClient(HttpClient httpClient, TimeProvider timeProvider) : IGtfsRealtimeClient
{
    public async Task<GtfsRealtimeResponse> FetchAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        var payload = await httpClient.GetByteArrayAsync(url, cancellationToken);

        return new GtfsRealtimeResponse(
            FeedMessage.Parser.ParseFrom(payload),
            payload,
            timeProvider.GetUtcNow().UtcDateTime);
    }
}
