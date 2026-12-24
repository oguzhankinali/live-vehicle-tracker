using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace VehicleTracker.Infrastructure.Workers;

/// <summary>Runs one unit of work immediately and then on a fixed interval until shutdown.</summary>
public abstract class PeriodicWorker(TimeSpan interval, ILogger logger) : BackgroundService
{
    protected abstract Task RunOnceAsync(CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("{Worker} started with an interval of {Interval}.", GetType().Name, interval);

        using var timer = new PeriodicTimer(interval);

        try
        {
            do
            {
                await RunSafelyAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("{Worker} is stopping.", GetType().Name);
        }
    }

    private async Task RunSafelyAsync(CancellationToken cancellationToken)
    {
        try
        {
            await RunOnceAsync(cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(exception, "{Worker} failed; retrying in {Interval}.", GetType().Name, interval);
        }
    }
}
