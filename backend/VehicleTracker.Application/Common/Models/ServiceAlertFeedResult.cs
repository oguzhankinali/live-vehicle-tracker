using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Models;

/// <param name="ContentHash">Changes only when an alert changes, unlike the feed's own timestamp.</param>
public sealed record ServiceAlertFeedResult(IReadOnlyList<ServiceAlert> Alerts, string ContentHash);
