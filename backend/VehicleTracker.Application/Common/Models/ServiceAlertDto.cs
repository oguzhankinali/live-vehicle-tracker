using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Models;

public sealed record ServiceAlertDto(
    string Id,
    IReadOnlyList<AlertTextDto> Header,
    IReadOnlyList<AlertTextDto> Description,
    IReadOnlyList<AlertInformedEntityDto> InformedEntities,
    DateTime? StartsAtUtc,
    DateTime? EndsAtUtc,
    string? Url)
{
    public static ServiceAlertDto From(ServiceAlert alert, DateTime nowUtc)
    {
        var period = alert.FindPeriodAt(nowUtc);

        return new ServiceAlertDto(
            alert.Id,
            alert.Header.Select(AlertTextDto.From).ToList(),
            alert.Description.Select(AlertTextDto.From).ToList(),
            alert.InformedEntities.Select(AlertInformedEntityDto.From).ToList(),
            period?.StartUtc,
            period?.EndUtc,
            alert.Url);
    }
}
