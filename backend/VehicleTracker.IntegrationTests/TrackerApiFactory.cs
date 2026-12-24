using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NSubstitute;
using Testcontainers.PostgreSql;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Workers;

namespace VehicleTracker.IntegrationTests;

/// <summary>
/// The real API on a real TimescaleDB. Only the Entur feeds are replaced, and the polling workers
/// are removed so that each test decides when a poll happens.
/// </summary>
public sealed class TrackerApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private static readonly Type[] PollingWorkers =
        [typeof(VehicleIngestionWorker), typeof(ServiceAlertWorker), typeof(TripUpdateWorker)];

    private readonly PostgreSqlContainer _database =
        new PostgreSqlBuilder("timescale/timescaledb-ha:pg16").Build();

    public IVehicleFeedService VehicleFeed { get; } = Substitute.For<IVehicleFeedService>();

    public IServiceAlertFeedService AlertFeed { get; } = Substitute.For<IServiceAlertFeedService>();

    public ITripUpdateFeedService TripFeed { get; } = Substitute.For<ITripUpdateFeedService>();

    public ITransitReferenceProvider ReferenceProvider { get; } = Substitute.For<ITransitReferenceProvider>();

    public Task InitializeAsync() => _database.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await _database.DisposeAsync();
    }

    public async Task PollVehiclesAsync(params VehiclePositionRecord[] records)
    {
        VehicleFeed.FetchLatestPositionsAsync(Arg.Any<CancellationToken>()).Returns(new VehicleFeedResult(
            records,
            FeedTimestamp: DateTime.UtcNow,
            ReceivedAtUtc: DateTime.UtcNow,
            PayloadSizeBytes: 1,
            PayloadSha256: Guid.NewGuid().ToString(),
            Duration: TimeSpan.Zero));

        await Services.GetRequiredService<IVehicleIngestionService>().IngestOnceAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:DefaultConnection", _database.GetConnectionString());
        builder.UseSetting("Swagger:Enabled", "true");

        builder.ConfigureTestServices(services =>
        {
            var workers = services
                .Where(service => service.ServiceType == typeof(IHostedService)
                    && PollingWorkers.Contains(service.ImplementationType))
                .ToList();
            workers.ForEach(worker => services.Remove(worker));

            services.Replace(ServiceDescriptor.Singleton(VehicleFeed));
            services.Replace(ServiceDescriptor.Singleton(AlertFeed));
            services.Replace(ServiceDescriptor.Singleton(TripFeed));
            services.Replace(ServiceDescriptor.Singleton(ReferenceProvider));
        });
    }
}
