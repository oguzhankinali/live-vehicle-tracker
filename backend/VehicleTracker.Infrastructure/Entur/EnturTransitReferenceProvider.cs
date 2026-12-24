using System.Globalization;
using Microsoft.Extensions.Caching.Memory;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Infrastructure.Entur.JourneyPlanner;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class EnturTransitReferenceProvider(
    IJourneyPlannerClient client,
    IMemoryCache cache) : ITransitReferenceProvider
{
    private const string DateFormat = "yyyy-MM-dd";
    private const string StopPlaceMarker = ":StopPlace:";

    private static readonly MemoryCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(12),
        Size = 1
    };

    public Task<IReadOnlyDictionary<string, LineDto>?> GetLinesAsync(CancellationToken cancellationToken = default) =>
        GetOrFetchAsync<IReadOnlyDictionary<string, LineDto>>("lines", async () =>
        {
            var data = await client.QueryAsync<LinesData>(JourneyPlannerQueries.Lines, new { }, cancellationToken);

            return data?.Lines.ToDictionary(line => line.Id, ToLineDto);
        });

    public Task<IReadOnlyDictionary<string, string>> GetStopNamesAsync(
        IReadOnlyCollection<string> stopIds,
        CancellationToken cancellationToken = default) =>
        GetOrFetchManyAsync("stop", stopIds, async missingIds =>
        {
            var data = await client.QueryAsync<StopsData>(
                JourneyPlannerQueries.Stops,
                new
                {
                    quayIds = missingIds.Where(id => !IsStopPlace(id)),
                    stopPlaceIds = missingIds.Where(IsStopPlace)
                },
                cancellationToken);

            return data is null
                ? null
                : (data.Quays ?? []).Concat(data.StopPlaces ?? [])
                    .Where(stop => stop?.Id is not null)
                    .ToDictionary(stop => stop!.Id!, stop => stop!.Name);
        });

    public Task<IReadOnlyDictionary<string, string>> GetTripLineIdsAsync(
        IReadOnlyCollection<string> tripIds,
        CancellationToken cancellationToken = default) =>
        GetOrFetchManyAsync("trip-line", tripIds, async missingIds =>
        {
            var data = await client.QueryAsync<Dictionary<string, TripLineNode?>>(
                JourneyPlannerQueries.CreateTripLines(missingIds.Count),
                missingIds.Index().ToDictionary(trip => $"id{trip.Index}", trip => trip.Item),
                cancellationToken);

            return data?.Values
                .Where(trip => trip is not null)
                .ToDictionary(trip => trip!.Id, trip => trip!.Line?.Id);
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

    public Task<IReadOnlyList<PlannedCall>?> GetPlannedCallsAsync(
        string tripId,
        DateOnly serviceDate,
        CancellationToken cancellationToken = default)
    {
        var date = serviceDate.ToString(DateFormat, CultureInfo.InvariantCulture);

        return GetOrFetchAsync<IReadOnlyList<PlannedCall>>($"calls:{tripId}:{date}", async () =>
        {
            var data = await client.QueryAsync<EstimatedCallsData>(
                JourneyPlannerQueries.PlannedCalls, new { id = tripId, date }, cancellationToken);

            return data?.ServiceJourney?.EstimatedCalls?
                .Where(call => call.Quay?.Id is not null)
                .Select(call => new PlannedCall(call.Quay!.Id!, call.Quay.Name, call.AimedArrivalTime.UtcDateTime))
                .ToList();
        });
    }

    private static LineDto ToLineDto(LineNode line) => new(
        line.Id,
        line.PublicCode,
        LineNames.RemoveCode(line.Name, line.PublicCode),
        line.TransportMode,
        line.Authority?.Name,
        line.Operator?.Name);

    private static bool IsStopPlace(string stopId) => stopId.Contains(StopPlaceMarker, StringComparison.Ordinal);

    /// <summary>Asks for all identifiers that are not cached yet in one query.</summary>
    private async Task<IReadOnlyDictionary<string, string>> GetOrFetchManyAsync(
        string cachePrefix,
        IReadOnlyCollection<string> ids,
        Func<IReadOnlyList<string>, Task<Dictionary<string, string?>?>> fetch)
    {
        string CreateKey(string id) => $"{cachePrefix}:{id}";

        var missingIds = ids.Where(id => !cache.TryGetValue(CreateKey(id), out _)).ToList();

        if (missingIds.Count > 0 && await fetch(missingIds) is { } fetched)
        {
            // Unknown identifiers are remembered as well, otherwise every request would ask for them again.
            foreach (var id in missingIds)
            {
                cache.Set(CreateKey(id), fetched.GetValueOrDefault(id), CacheOptions);
            }
        }

        var values = new Dictionary<string, string>();

        foreach (var id in ids)
        {
            if (cache.Get<string?>(CreateKey(id)) is { } value)
            {
                values[id] = value;
            }
        }

        return values;
    }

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
            cache.Set(cacheKey, value, CacheOptions);
        }

        return value;
    }
}
