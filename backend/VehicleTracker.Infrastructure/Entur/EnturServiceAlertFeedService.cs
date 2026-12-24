using System.Security.Cryptography;
using Google.Protobuf;
using Microsoft.Extensions.Options;
using TransitRealtime;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class EnturServiceAlertFeedService(
    IGtfsRealtimeClient client,
    IOptions<EnturOptions> options) : IServiceAlertFeedService
{
    // Some operators send this placeholder instead of leaving the language out.
    private const string UnspecifiedLanguage = "unspecified";

    public async Task<ServiceAlertFeedResult> FetchAlertsAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.FetchAsync(options.Value.ServiceAlertsUrl, cancellationToken);
        var entities = response.Message.Entity
            .Where(entity => entity.Alert is not null && !string.IsNullOrWhiteSpace(entity.Id))
            .OrderBy(entity => entity.Id, StringComparer.Ordinal)
            .ToList();

        return new ServiceAlertFeedResult(entities.Select(Map).ToList(), ComputeContentHash(entities));
    }

    private static string ComputeContentHash(IEnumerable<FeedEntity> entities)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

        foreach (var entity in entities)
        {
            hash.AppendData(entity.ToByteArray());
        }

        return Convert.ToHexString(hash.GetHashAndReset());
    }

    private static ServiceAlert Map(FeedEntity entity)
    {
        var alert = entity.Alert;

        return new ServiceAlert(
            entity.Id,
            MapPeriods(alert),
            alert.InformedEntity
                .Select(informed => new AlertInformedEntity(
                    ProtobufValues.NullIfEmpty(informed.RouteId),
                    ProtobufValues.NullIfEmpty(informed.StopId),
                    ProtobufValues.NullIfEmpty(informed.Trip?.TripId)))
                .Distinct()
                .ToList(),
            MapTexts(alert.HeaderText),
            MapTexts(alert.DescriptionText),
            ProtobufValues.NullIfEmpty(alert.Url?.Translation.FirstOrDefault()?.Text));
    }

    private static List<AlertPeriod> MapPeriods(Alert alert)
    {
        // Deprecated in the specification, but the only period field Entur fills in.
#pragma warning disable CS0612
        var periods = alert.ActivePeriod;
#pragma warning restore CS0612

        return periods
            .Select(period => new AlertPeriod(
                ProtobufValues.ToUtcDateTime(period.Start),
                ProtobufValues.ToUtcDateTime(period.End)))
            .ToList();
    }

    private static List<AlertText> MapTexts(TranslatedString? text) =>
        text?.Translation
            .Where(translation => !string.IsNullOrWhiteSpace(translation.Text))
            .Select(translation => new AlertText(translation.Text.Trim(), MapLanguage(translation.Language)))
            .ToList() ?? [];

    private static string? MapLanguage(string? language) =>
        string.Equals(language, UnspecifiedLanguage, StringComparison.OrdinalIgnoreCase)
            ? null
            : ProtobufValues.NullIfEmpty(language)?.ToLowerInvariant();
}
