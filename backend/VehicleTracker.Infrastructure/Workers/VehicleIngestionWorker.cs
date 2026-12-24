using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.Infrastructure.Workers;

public sealed class VehicleIngestionWorker(
    IVehicleIngestionService ingestionService,
    IVehicleWriteQueue writeQueue,
    IOptions<IngestionOptions> options,
    ILogger<VehicleIngestionWorker> logger) : PeriodicWorker(options.Value.PollInterval, logger)
{
    protected override Task RunOnceAsync(CancellationToken cancellationToken) =>
        ingestionService.IngestOnceAsync(cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await base.ExecuteAsync(stoppingToken);
        }
        finally
        {
            // Lets DbWriterWorker drain the remaining batches and then finish.
            writeQueue.Complete();
        }
    }
}
