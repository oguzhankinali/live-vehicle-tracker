using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.Infrastructure.Workers;

public sealed class ServiceAlertWorker(
    IServiceAlertIngestionService ingestionService,
    IOptions<IngestionOptions> options,
    ILogger<ServiceAlertWorker> logger) : PeriodicWorker(options.Value.ServiceAlertInterval, logger)
{
    protected override Task RunOnceAsync(CancellationToken cancellationToken) =>
        ingestionService.IngestOnceAsync(cancellationToken);
}
