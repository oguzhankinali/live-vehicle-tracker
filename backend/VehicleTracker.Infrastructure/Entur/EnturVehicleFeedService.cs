using System.Diagnostics;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class EnturVehicleFeedService(
    IGtfsRealtimeClient client,
    IOptions<EnturOptions> options) : IVehicleFeedService
{
    public async Task<VehicleFeedResult> FetchLatestPositionsAsync(CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var response = await client.FetchAsync(options.Value.VehiclePositionsUrl, cancellationToken);

        var records = new List<VehiclePositionRecord>(response.Message.Entity.Count);
        var skipped = new Dictionary<VehicleSkipReason, int>();

        foreach (var entity in response.Message.Entity)
        {
            var record = VehiclePositionMapper.Map(entity, response.ReceivedAtUtc, out var skipReason);

            if (record is not null)
            {
                records.Add(record);
            }
            else
            {
                skipped[skipReason] = skipped.GetValueOrDefault(skipReason) + 1;
            }
        }

        return new VehicleFeedResult(
            Records: records,
            FeedTimestamp: ProtobufValues.ToUtcDateTime(response.Message.Header?.Timestamp ?? 0),
            ReceivedAtUtc: response.ReceivedAtUtc,
            PayloadSizeBytes: response.Payload.LongLength,
            PayloadSha256: Convert.ToHexString(SHA256.HashData(response.Payload)),
            Duration: stopwatch.Elapsed,
            SkippedWithoutPosition: skipped.GetValueOrDefault(VehicleSkipReason.NoPosition),
            SkippedWithoutFeedEntityId: skipped.GetValueOrDefault(VehicleSkipReason.NoEntityId),
            SkippedWithoutVehicleId: skipped.GetValueOrDefault(VehicleSkipReason.NoVehicleId),
            SkippedWithoutTimestamp: skipped.GetValueOrDefault(VehicleSkipReason.NoTimestamp),
            SkippedInvalidCoordinates: skipped.GetValueOrDefault(VehicleSkipReason.InvalidCoordinates));
    }
}
