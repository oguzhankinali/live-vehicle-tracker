using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var options = scope.ServiceProvider.GetRequiredService<IOptions<IngestionOptions>>().Value;
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        await db.Database.MigrateAsync(cancellationToken);

        // Applies to chunks created from now on; existing chunks keep their size.
        var chunkSeconds = (int)options.ChunkInterval.TotalSeconds;
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_chunk_time_interval('vehicle_positions', make_interval(secs => {chunkSeconds}));",
            cancellationToken);

        logger.LogInformation("Database is migrated. Chunk interval: {ChunkInterval}.", options.ChunkInterval);
    }
}
