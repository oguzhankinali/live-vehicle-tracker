using System.Globalization;
using Microsoft.Extensions.Options;
using TransitRealtime;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Options;

using FeedStopTimeUpdate = TransitRealtime.TripUpdate.Types.StopTimeUpdate;
using StopRelationship = TransitRealtime.TripUpdate.Types.StopTimeUpdate.Types.ScheduleRelationship;
using TripRelationship = TransitRealtime.TripDescriptor.Types.ScheduleRelationship;
using TripUpdate = VehicleTracker.Domain.Entities.TripUpdate;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class EnturTripUpdateFeedService(
    IGtfsRealtimeClient client,
    IOptions<EnturOptions> options) : ITripUpdateFeedService
{
    // The specification demands yyyyMMdd, but some operators in the feed send yyyy-MM-dd.
    private static readonly string[] ServiceDateFormats = ["yyyyMMdd", "yyyy-MM-dd"];

    public async Task<IReadOnlyList<TripUpdate>> FetchTripUpdatesAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.FetchAsync(options.Value.TripUpdatesUrl, cancellationToken);

        return response.Message.Entity
            .Where(entity => !string.IsNullOrWhiteSpace(entity.TripUpdate?.Trip?.TripId))
            .Select(entity => Map(entity.TripUpdate))
            .ToList();
    }

    private static TripUpdate Map(TransitRealtime.TripUpdate update) => new(
        update.Trip.TripId,
        ParseServiceDate(update.Trip.StartDate),
        update.Trip.ScheduleRelationship is TripRelationship.Canceled,
        update.StopTimeUpdate.Select(MapStop).ToList());

    private static StopTimeUpdate MapStop(FeedStopTimeUpdate stop) => new(
        ProtobufValues.NullIfEmpty(stop.StopId),
        GetDelay(stop.Arrival) ?? GetDelay(stop.Departure),
        stop.ScheduleRelationship is StopRelationship.Skipped);

    private static int? GetDelay(TransitRealtime.TripUpdate.Types.StopTimeEvent? stopEvent) =>
        stopEvent is { HasDelay: true } ? stopEvent.Delay : null;

    private static DateOnly? ParseServiceDate(string? value) =>
        DateOnly.TryParseExact(
            value,
            ServiceDateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date)
            ? date
            : null;
}
