namespace VehicleTracker.Application.Common.Interfaces;

public interface IServiceAlertIngestionService
{
    Task IngestOnceAsync(CancellationToken cancellationToken = default);
}
