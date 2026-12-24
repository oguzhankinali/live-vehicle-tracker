using Microsoft.Extensions.Caching.Memory;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Infrastructure.Entur.JourneyPlanner;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class EnturTransitReferenceProvider(
    IJourneyPlannerClient client,
    IMemoryCache cache) : ITransitReferenceProvider
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(12);

    public Task<LineReferenceDto?> GetLineAsync(string lineId, CancellationToken cancellationToken = default) =>
        GetOrFetchAsync($"line:{lineId}", async () =>
        {
            var data = await client.QueryAsync<LineData>(
                JourneyPlannerQueries.Line, new { id = lineId }, cancellationToken);

            return data?.Line is { } line
                ? new LineReferenceDto(line.Id, line.PublicCode, line.Name, line.TransportMode, line.Operator?.Name)
                : null;
        });

    public Task<StopReferenceDto?> GetStopAsync(string quayId, CancellationToken cancellationToken = default) =>
        GetOrFetchAsync($"quay:{quayId}", async () =>
        {
            var data = await client.QueryAsync<QuayData>(
                JourneyPlannerQueries.Quay, new { id = quayId }, cancellationToken);

            return data?.Quay is { Name: { Length: > 0 } name } quay
                ? new StopReferenceDto(quay.Id ?? quayId, name, quay.StopPlace?.Name)
                : null;
        });

    public Task<TripReferenceDto?> GetTripAsync(string tripId, CancellationToken cancellationToken = default) =>
        GetOrFetchAsync($"trip:{tripId}", async () =>
        {
            var data = await client.QueryAsync<ServiceJourneyData>(
                JourneyPlannerQueries.ServiceJourney, new { id = tripId }, cancellationToken);

            if (data?.ServiceJourney is not { } journey)
            {
                return null;
            }

            var first = journey.PassingTimes?.FirstOrDefault();
            var last = journey.PassingTimes?.LastOrDefault();

            return new TripReferenceDto(
                journey.Id,
                journey.PublicCode,
                Origin: first?.Quay?.Name,
                Destination: first?.DestinationDisplay?.FrontText ?? last?.Quay?.Name);
        });

    /// <summary>Failed lookups are not cached, so a short Entur outage does not hide names for hours.</summary>
    private async Task<T?> GetOrFetchAsync<T>(string cacheKey, Func<Task<T?>> fetch) where T : class
    {
        if (cache.TryGetValue(cacheKey, out T? cached))
        {
            return cached;
        }

        var value = await fetch();

        if (value is not null)
        {
            cache.Set(cacheKey, value, CacheDuration);
        }

        return value;
    }
}
