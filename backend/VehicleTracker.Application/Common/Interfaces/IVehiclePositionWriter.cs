using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehiclePositionWriter
{
    /// <returns>The number of rows actually inserted; already stored records are not counted.</returns>
    Task<int> WriteAsync(
        IReadOnlyList<VehiclePositionRecord> records,
        CancellationToken cancellationToken = default);
}
