using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehiclePublisher
{
    /// <summary>Queues the updates for every connected client without waiting for delivery.</summary>
    void PublishUpdates(IReadOnlyList<VehiclePositionRecord> updates);
}
