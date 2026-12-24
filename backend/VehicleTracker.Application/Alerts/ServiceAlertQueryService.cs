using System.Text.Json;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Application.Alerts;

public sealed class ServiceAlertQueryService(
    IServiceAlertStore store,
    TimeProvider timeProvider) : IServiceAlertQueryService
{
    public IReadOnlyList<ServiceAlertDto> GetActive()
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
