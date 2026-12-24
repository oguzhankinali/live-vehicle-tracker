using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Ingestion;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Interfaces;

public interface ISnapshotChangeDetector
{
    DetectionResult Detect(VehicleFeedResult feed, TimeSpan retention);

    /// <summary>Marks records as handled so that the next snapshot only yields newer ones.</summary>
    void Acknowledge(IReadOnlyList<VehiclePositionRecord> processedRecords, string payloadSha256);
}
