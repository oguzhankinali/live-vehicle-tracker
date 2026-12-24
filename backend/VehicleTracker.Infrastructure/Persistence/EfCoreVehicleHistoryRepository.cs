using Microsoft.EntityFrameworkCore;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Persistence;

public sealed class EfCoreVehicleHistoryRepository(ApplicationDbContext dbContext) : IVehicleHistoryRepository
{
    public async Task<PagedResult<VehiclePositionRecord>> GetHistoryAsync(
        VehicleHistoryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var positions = dbContext.VehiclePositions
            .AsNoTracking()
            .Where(position => position.VehicleId == criteria.VehicleId
                && position.Timestamp >= criteria.FromUtc
                && position.Timestamp <= criteria.ToUtc);

        var totalCount = await positions.CountAsync(cancellationToken);

        var items = await positions
            .OrderByDescending(position => position.Timestamp)
            .ThenBy(position => position.FeedEntityId)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<VehiclePositionRecord>(items, totalCount, criteria.Page, criteria.PageSize);
    }
}
