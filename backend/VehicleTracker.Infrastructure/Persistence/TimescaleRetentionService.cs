using Npgsql;
using NpgsqlTypes;
using VehicleTracker.Application.Common.Interfaces;

namespace VehicleTracker.Infrastructure.Persistence;

public sealed class TimescaleRetentionService(NpgsqlDataSource dataSource) : IVehicleRetentionService
{
    private const int CommandTimeoutSeconds = 30;

    // drop_chunks removes whole chunk tables instead of deleting rows, which avoids long locks and bloat.
    private const string DropChunksSql = """
        SELECT count(*)
        FROM drop_chunks('vehicle_positions', older_than => @cutoff);
        """;

    public async Task<int> DropChunksOlderThanAsync(
        DateTime thresholdUtc,
        CancellationToken cancellationToken = default)
    {
        await using var command = dataSource.CreateCommand(DropChunksSql);
        command.CommandTimeout = CommandTimeoutSeconds;
        command.Parameters.Add(new NpgsqlParameter("cutoff", NpgsqlDbType.TimestampTz) { Value = thresholdUtc });

        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }
}
