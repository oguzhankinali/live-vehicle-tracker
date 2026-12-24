using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Ingestion;

namespace VehicleTracker.WebApi.HealthChecks;

/// <summary>Degraded, not unhealthy: with a silent feed the stored history can still be served.</summary>
public sealed class IngestionHealthCheck(
    ISystemMetricsService metrics,
    IOptions<IngestionOptions> options,
    TimeProvider timeProvider) : IHealthCheck
{
    private const int MaxMissedPolls = 10;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var lastPoll = metrics.GetStatus().LastSuccessfulPollUtc;
        var oldestAccepted = timeProvider.GetUtcNow().UtcDateTime - options.Value.PollInterval * MaxMissedPolls;

        return Task.FromResult(lastPoll >= oldestAccepted
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Degraded($"Last successful poll: {lastPoll?.ToString("O") ?? "never"}."));
    }
}
