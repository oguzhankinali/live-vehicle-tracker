using VehicleTracker.Application.Common.Interfaces;

namespace VehicleTracker.Application.Trips;

public sealed class TripUpdateIngestionService(
    ITripUpdateFeedService feedService,
    ITripUpdateStore store) : ITripUpdateIngestionService
{
    public async Task IngestOnceAsync(CancellationToken cancellationToken = default) =>
        store.ReplaceAll(await feedService.FetchTripUpdatesAsync(cancellationToken));
}
