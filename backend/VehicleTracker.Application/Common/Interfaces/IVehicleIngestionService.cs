namespace VehicleTracker.Application.Common.Interfaces;

public interface IVehicleIngestionService
{
    Task IngestOnceAsync(CancellationToken cancellationToken = default);
}
