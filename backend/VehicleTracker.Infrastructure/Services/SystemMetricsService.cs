using System.Collections.Concurrent;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.Infrastructure.Services;

public sealed class SystemMetricsService(TimeProvider timeProvider) : ISystemMetricsService
{
    private const int SecondsPerMinute = 60;
    private const int WindowMinutes = 60;

    private readonly DateTimeOffset _startedAt = timeProvider.GetUtcNow();

    // Written records grouped by minute; the sum of the last 60 buckets is the hourly count.
    private readonly ConcurrentDictionary<long, long> _recordsByMinute = new();

    private long _lastSuccessfulPollTicks;
    private long _totalRecordsWritten;
    private int _failedPollAttempts;
    private int _connectedClientCount;

    public void RecordSuccessfulPoll() =>
        Interlocked.Exchange(ref _lastSuccessfulPollTicks, timeProvider.GetUtcNow().UtcTicks);

    public void RecordFailedPoll() => Interlocked.Increment(ref _failedPollAttempts);

    public void RecordRecordsWritten(int count)
    {
        if (count <= 0)
        {
            return;
        }

        Interlocked.Add(ref _totalRecordsWritten, count);
        _recordsByMinute.AddOrUpdate(CurrentMinute(), count, (_, existing) => existing + count);
        RemoveBucketsOutsideWindow();
    }

    public void IncrementConnectedClients() => Interlocked.Increment(ref _connectedClientCount);

    public void DecrementConnectedClients() => Interlocked.Decrement(ref _connectedClientCount);

    public SystemStatusDto GetStatus()
    {
        RemoveBucketsOutsideWindow();

        var lastPollTicks = Interlocked.Read(ref _lastSuccessfulPollTicks);

        return new SystemStatusDto(
            LastSuccessfulPollUtc: lastPollTicks == 0 ? null : new DateTime(lastPollTicks, DateTimeKind.Utc),
            RecordsWrittenLastHour: _recordsByMinute.Values.Sum(),
            TotalRecordsWritten: Interlocked.Read(ref _totalRecordsWritten),
            FailedPollAttempts: Volatile.Read(ref _failedPollAttempts),
            ConnectedClientCount: Volatile.Read(ref _connectedClientCount),
            UptimeSeconds: (timeProvider.GetUtcNow() - _startedAt).TotalSeconds);
    }

    private long CurrentMinute() => timeProvider.GetUtcNow().ToUnixTimeSeconds() / SecondsPerMinute;

    private void RemoveBucketsOutsideWindow()
    {
        var oldestMinute = CurrentMinute() - WindowMinutes;

        foreach (var minute in _recordsByMinute.Keys.Where(minute => minute <= oldestMinute))
        {
            _recordsByMinute.TryRemove(minute, out _);
        }
    }
}
