using System.Collections.Concurrent;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Persistence;

public sealed class InMemoryVehicleLiveStateStore : IVehicleLiveStateStore
{
    private readonly ConcurrentDictionary<string, VehiclePositionRecord> _latestByVehicle = new();

    public IReadOnlyList<VehiclePositionRecord> GetAllLatest() => _latestByVehicle.Values.ToList();

    public void Update(IReadOnlyList<VehiclePositionRecord> freshRecords)
    {
        foreach (var record in freshRecords)
        {
            _latestByVehicle.AddOrUpdate(
                record.VehicleId,
                record,
                (_, existing) => record.Timestamp >= existing.Timestamp ? record : existing);
        }
    }

    public void PruneStaleVehicles(DateTime thresholdUtc)
    {
        foreach (var entry in _latestByVehicle)
        {
            if (entry.Value.Timestamp < thresholdUtc)
            {
                // Removes the pair only if it is unchanged, so a concurrent update is never lost.
                _latestByVehicle.TryRemove(entry);
            }
        }
    }
}
