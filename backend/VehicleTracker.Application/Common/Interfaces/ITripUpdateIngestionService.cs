namespace VehicleTracker.Application.Common.Interfaces;

public interface ITripUpdateIngestionService
{
    Task IngestOnceAsync(CancellationToken cancellationToken = default);
}
