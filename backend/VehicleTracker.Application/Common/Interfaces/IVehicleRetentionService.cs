namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleRetentionService
{
    /// <returns>The number of dropped chunks.</returns>
    Task<int> DropChunksOlderThanAsync(
        DateTime thresholdUtc,
        CancellationToken cancellationToken = default);
}
