using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Ingestion;

/// <summary>
/// The feed repeats the full snapshot on every poll. This keeps only observations that are
/// newer than the last one accepted for the same feed entity.
/// </summary>
public sealed class SnapshotChangeDetector : ISnapshotChangeDetector
{
    private readonly Dictionary<string, DateTime> _lastObservedByEntity = [];
    private string? _lastPayloadSha256;

    public DetectionResult Detect(VehicleFeedResult feed, TimeSpan retention)
    {
        if (feed.PayloadSha256 == _lastPayloadSha256)
        {
            return new DetectionResult(SnapshotDisposition.DuplicatePayload, [], 0, 0);
        }

        var threshold = feed.ReceivedAtUtc - retention;
        var accepted = new List<VehiclePositionRecord>();
        var skippedOutsideRetention = 0;
        var skippedNotNewer = 0;

        foreach (var record in feed.Records)
        {
            if (record.Timestamp < threshold)
            {
                skippedOutsideRetention++;
            }
            else if (_lastObservedByEntity.TryGetValue(record.FeedEntityId, out var lastObserved)
                && record.Timestamp <= lastObserved)
            {
                skippedNotNewer++;
            }
            else
            {
                accepted.Add(record);
            }
        }

        RemoveObservationsOlderThan(threshold);

        return new DetectionResult(
            SnapshotDisposition.Processed,
            accepted,
            skippedOutsideRetention,
            skippedNotNewer);
    }

    public void Acknowledge(
        IReadOnlyList<VehiclePositionRecord> processedRecords,
        string payloadSha256)
    {
        foreach (var record in processedRecords)
        {
            if (!_lastObservedByEntity.TryGetValue(record.FeedEntityId, out var current)
                || record.Timestamp > current)
            {
                _lastObservedByEntity[record.FeedEntityId] = record.Timestamp;
            }
        }

        _lastPayloadSha256 = payloadSha256;
    }

    private void RemoveObservationsOlderThan(DateTime threshold)
    {
        // Removing entries while enumerating a Dictionary is allowed since .NET Core 3.0.
        foreach (var (entityId, observedAt) in _lastObservedByEntity)
        {
            if (observedAt < threshold)
            {
                _lastObservedByEntity.Remove(entityId);
            }
        }
    }
}
