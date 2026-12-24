using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Persistence;

/// <summary>Every poll returns all alerts, so the last answer is the whole state and needs no table.</summary>
public sealed class InMemoryServiceAlertStore : IServiceAlertStore
{
    private volatile ServiceAlertFeedResult? _current;

    public IReadOnlyList<ServiceAlert> GetAll() => _current?.Alerts ?? [];

    public bool TryReplace(ServiceAlertFeedResult feed)
    {
        if (_current?.ContentHash == feed.ContentHash)
        {
            return false;
        }

        _current = feed;
        return true;
    }
}
