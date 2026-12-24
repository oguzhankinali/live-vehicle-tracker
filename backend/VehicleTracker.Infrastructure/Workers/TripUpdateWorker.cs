using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.Infrastructure.Workers;

public sealed class TripUpdateWorker(
    ITripUpdateIngestionService ingestionService,
    IOptions<IngestionOptions> options,
    ILogger<TripUpdateWorker> logger) : PeriodicWorker(options.Value.TripUpdateInterval, logger)
{
    protected override Task RunOnceAsync(CancellationToken cancellationToken) =>
        ingestionService.IngestOnceAsync(cancellationToken);
}
