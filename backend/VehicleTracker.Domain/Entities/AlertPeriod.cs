namespace VehicleTracker.Domain.Entities;

/// <summary>A missing bound means the period is open on that side.</summary>
public sealed record AlertPeriod(DateTime? StartUtc, DateTime? EndUtc)
{
    public bool Contains(DateTime utc) =>
        (StartUtc is null || StartUtc <= utc) && (EndUtc is null || utc <= EndUtc);
}
