using VehicleTracker.Infrastructure.Services;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class SystemMetricsServiceTests
{
    private readonly FixedTimeProvider _time = new(TestVehicles.Now);
    private readonly SystemMetricsService _metrics;

    public SystemMetricsServiceTests()
    {
        _metrics = new SystemMetricsService(_time);
    }

    [Fact]
    public void LastSuccessfulPoll_IsEmptyUntilTheFirstPoll()
    {
        Assert.Null(_metrics.GetStatus().LastSuccessfulPollUtc);

        _metrics.RecordSuccessfulPoll();

        Assert.Equal(TestVehicles.Now, _metrics.GetStatus().LastSuccessfulPollUtc);
    }

    [Fact]
    public void HourlyCount_DropsRecordsOlderThanAnHour()
    {
        _metrics.RecordRecordsWritten(10);
        _time.UtcNow += TimeSpan.FromMinutes(59);
        _metrics.RecordRecordsWritten(5);

        Assert.Equal(15, _metrics.GetStatus().RecordsWrittenLastHour);

        _time.UtcNow += TimeSpan.FromMinutes(1);
        var status = _metrics.GetStatus();

        Assert.Equal(5, status.RecordsWrittenLastHour);
        Assert.Equal(15, status.TotalRecordsWritten);
        Assert.Equal(3600, status.UptimeSeconds);
    }

    [Fact]
    public void ConnectedClients_AreCounted()
    {
        _metrics.IncrementConnectedClients();
        _metrics.IncrementConnectedClients();
        _metrics.DecrementConnectedClients();

        Assert.Equal(1, _metrics.GetStatus().ConnectedClientCount);
    }
}
