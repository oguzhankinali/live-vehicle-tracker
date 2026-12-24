using System.Text.Json;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Alerts;

public sealed class ServiceAlertQueryService(
    IServiceAlertStore store,
    ITransitReferenceProvider references,
    TimeProvider timeProvider) : IServiceAlertQueryService
{
    public async Task<IReadOnlyList<ServiceAlertDto>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var alerts = GetActive();
        var entities = alerts.SelectMany(alert => alert.InformedEntities).ToList();

        var stopNames = await references.GetStopNamesAsync(
            CollectIds(entities.Select(entity => entity.StopId)), cancellationToken);
        var tripLineIds = await references.GetTripLineIdsAsync(
            CollectIds(entities.Where(entity => entity.RouteId is null).Select(entity => entity.TripId)),
            cancellationToken);

        return alerts
            .Select(alert => alert with
            {
                InformedEntities = alert.InformedEntities
                    .Select(entity => Complete(entity, stopNames, tripLineIds))
                    .ToList()
            })
            .ToList();
    }

    private static List<string> CollectIds(IEnumerable<string?> ids) => ids.OfType<string>().Distinct().ToList();

    /// <summary>Many alerts only name a trip. Its line tells readers whether the alert concerns them.</summary>
    private static AlertInformedEntityDto Complete(
        AlertInformedEntityDto entity,
        IReadOnlyDictionary<string, string> stopNames,
        IReadOnlyDictionary<string, string> tripLineIds) =>
        entity with
        {
            RouteId = entity.RouteId ?? tripLineIds.GetValueOrDefault(entity.TripId ?? string.Empty),
            StopName = stopNames.GetValueOrDefault(entity.StopId ?? string.Empty)
        };

    private List<ServiceAlertDto> GetActive()
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        return store.GetAll()
            .Where(alert => alert.HasText && alert.IsActiveAt(now))
            .Select(alert => ServiceAlertDto.From(alert, now))
            .GroupBy(CreateContentKey)
            .Select(Merge)
            .OrderByDescending(alert => alert.StartsAtUtc)
            .ToList();
    }

    private static string CreateContentKey(ServiceAlertDto alert) =>
        JsonSerializer.Serialize(new { alert.Header, alert.Description, alert.Url, alert.StartsAtUtc, alert.EndsAtUtc });

    // Operators often publish one message once per affected line. Readers should see it once.
    private static ServiceAlertDto Merge(IGrouping<string, ServiceAlertDto> sameContent) =>
        sameContent.First() with
        {
            InformedEntities = sameContent.SelectMany(alert => alert.InformedEntities).Distinct().ToList()
        };
}
