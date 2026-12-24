using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Extensions;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.Application.Vehicles;

public sealed class VehicleHistoryService(
    IVehicleHistoryRepository repository,
    IOptions<IngestionOptions> options,
    TimeProvider timeProvider) : IVehicleHistoryService
{
    public async Task<PagedResult<VehiclePositionDto>> GetHistoryAsync(
        string vehicleId,
        VehicleHistoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var retentionStart = now - options.Value.Retention;

        var from = request.From?.AsUtc() ?? retentionStart;
        var to = request.To?.AsUtc() ?? now;

        // Expired chunks may still exist for a moment, so the window is enforced here as well.
        from = from < retentionStart ? retentionStart : from;
        to = to > now ? now : to;

        if (from > to)
        {
            return PagedResult<VehiclePositionDto>.Empty(request.Page, request.PageSize);
        }

        var history = await repository.GetHistoryAsync(
            new VehicleHistoryCriteria(vehicleId, from, to, request.Page, request.PageSize),
            cancellationToken);

        return history.Map(VehiclePositionDto.From);
    }
}
