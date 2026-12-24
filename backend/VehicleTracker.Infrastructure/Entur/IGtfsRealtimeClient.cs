namespace VehicleTracker.Infrastructure.Entur;

public interface IGtfsRealtimeClient
{
    /// <summary>Downloads and decodes one GTFS-Realtime feed. Throws when the payload is not valid.</summary>
    Task<GtfsRealtimeResponse> FetchAsync(string url, CancellationToken cancellationToken = default);
}
