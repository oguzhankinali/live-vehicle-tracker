namespace VehicleTracker.Domain.Entities;

public sealed record ServiceAlert(
    string Id,
    IReadOnlyList<AlertPeriod> ActivePeriods,
    IReadOnlyList<AlertInformedEntity> InformedEntities,
    IReadOnlyList<AlertText> Header,
    IReadOnlyList<AlertText> Description,
    string? Url)
{
    public bool HasText => Header.Count > 0 || Description.Count > 0;

    /// <summary>GTFS-Realtime treats an alert without any period as active for as long as it is published.</summary>
    public bool IsActiveAt(DateTime utc) => ActivePeriods.Count == 0 || FindPeriodAt(utc) is not null;

    public AlertPeriod? FindPeriodAt(DateTime utc) => ActivePeriods.FirstOrDefault(period => period.Contains(utc));
}
