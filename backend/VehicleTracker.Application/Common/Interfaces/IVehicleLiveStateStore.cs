using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleLiveStateStore
{
    IReadOnlyList<VehiclePositionRecord> GetAllLatest();

    void Update(IReadOnlyList<VehiclePositionRecord> freshRecords);

    void PruneStaleVehicles(DateTime thresholdUtc);
}
