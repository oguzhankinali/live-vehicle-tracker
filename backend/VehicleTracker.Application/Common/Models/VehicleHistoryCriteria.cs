namespace VehicleTracker.Application.Common.Models;

/// <summary>Validated history query with a concrete UTC range, ready for the repository.</summary>
public sealed record VehicleHistoryCriteria(
    string VehicleId,
    DateTime FromUtc,
    DateTime ToUtc,
    int Page,
    int PageSize);
