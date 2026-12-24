namespace VehicleTracker.Application.Ingestion;

public sealed class IngestionOptions
{
    public const string SectionName = "Ingestion";

    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(3);

    public TimeSpan ServiceAlertInterval { get; set; } = TimeSpan.FromSeconds(30);

    public TimeSpan TripUpdateInterval { get; set; } = TimeSpan.FromSeconds(30);

    public TimeSpan Retention { get; set; } = TimeSpan.FromHours(3);

    public TimeSpan CleanupInterval { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>Data is dropped chunk by chunk, so expired data can outlive the retention by this long.</summary>
    public TimeSpan ChunkInterval { get; set; } = TimeSpan.FromMinutes(5);

    public bool HasPositiveIntervals() =>
        new[] { PollInterval, ServiceAlertInterval, TripUpdateInterval, Retention, CleanupInterval, ChunkInterval }
            .All(interval => interval > TimeSpan.Zero);
}
