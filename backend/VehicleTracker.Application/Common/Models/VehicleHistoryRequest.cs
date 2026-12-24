using VehicleTracker.Application.Common.Constants;

namespace VehicleTracker.Application.Common.Models;

/// <summary>History filter as sent by the client. Missing dates mean the whole retention window.</summary>
public sealed record VehicleHistoryRequest(
    DateTime? From = null,
    DateTime? To = null,
    int Page = PagingLimits.FirstPage,
    int PageSize = PagingLimits.DefaultPageSize);
