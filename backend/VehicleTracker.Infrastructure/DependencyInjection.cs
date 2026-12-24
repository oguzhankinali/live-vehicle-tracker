using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Ingestion;
using VehicleTracker.Infrastructure.Entur;
using VehicleTracker.Infrastructure.Options;
using VehicleTracker.Infrastructure.Persistence;
using VehicleTracker.Infrastructure.Services;
using VehicleTracker.Infrastructure.Workers;

namespace VehicleTracker.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "DefaultConnection";

    // Lookups of unknown identifiers are cached too, so a client could otherwise fill the memory.
    private const int MaxCachedReferences = 50_000;

    private static readonly TimeSpan PooledConnectionLifetime = TimeSpan.FromMinutes(2);

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return services
            .AddValidatedOptions(configuration)
            .AddPersistence(configuration)
            .AddEnturClients()
            .AddWorkers();
    }

    private static IServiceCollection AddValidatedOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<EnturOptions>()
            .Bind(configuration.GetSection(EnturOptions.SectionName))
            .Validate(options => options.HasValidUrls(), "Every Entur URL must be an absolute HTTPS address.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.ClientName), "Entur ClientName must not be empty.")
            .Validate(options => options.TimeoutSeconds > 0, "Entur TimeoutSeconds must be greater than zero.")
            .ValidateOnStart();

        services.AddOptions<IngestionOptions>()
            .Bind(configuration.GetSection(IngestionOptions.SectionName))
            .Validate(options => options.HasPositiveIntervals(), "Every Ingestion interval must be greater than zero.")
            .Validate(
                options => options.ChunkInterval.Ticks % TimeSpan.TicksPerSecond == 0,
                "Ingestion ChunkInterval must be a whole number of seconds.")
            .ValidateOnStart();

        return services;
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Database connection string '{ConnectionStringName}' is not configured.");
        }

        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddDbContext<ApplicationDbContext>((provider, options) =>
            options.UseNpgsql(provider.GetRequiredService<NpgsqlDataSource>()));

        services.AddSingleton<IVehiclePositionWriter, NpgsqlVehiclePositionWriter>();
        services.AddSingleton<IVehicleRetentionService, TimescaleRetentionService>();
        services.AddSingleton<IVehicleLiveStateStore, InMemoryVehicleLiveStateStore>();
        services.AddSingleton<IServiceAlertStore, InMemoryServiceAlertStore>();
        services.AddSingleton<ITripUpdateStore, InMemoryTripUpdateStore>();
        services.AddSingleton<ISystemMetricsService, SystemMetricsService>();
        services.AddScoped<IVehicleHistoryRepository, EfCoreVehicleHistoryRepository>();

        // One queue instance behind a write-only and a read-only interface.
        services.AddSingleton<DbWriteQueue>();
        services.AddSingleton<IVehicleWriteQueue>(provider => provider.GetRequiredService<DbWriteQueue>());
        services.AddSingleton<IVehicleWriteQueueReader>(provider => provider.GetRequiredService<DbWriteQueue>());

        return services;
    }

    private static IServiceCollection AddEnturClients(this IServiceCollection services)
    {
        services.AddMemoryCache(options => options.SizeLimit = MaxCachedReferences);

        services.AddHttpClient<IGtfsRealtimeClient, GtfsRealtimeClient>(ConfigureEnturClient)
            .ConfigurePrimaryHttpMessageHandler(CreateEnturHandler);
        services.AddHttpClient<IJourneyPlannerClient, JourneyPlannerClient>(ConfigureEnturClient)
            .ConfigurePrimaryHttpMessageHandler(CreateEnturHandler);

        services.AddSingleton<IVehicleFeedService, EnturVehicleFeedService>();
        services.AddSingleton<IServiceAlertFeedService, EnturServiceAlertFeedService>();
        services.AddSingleton<ITripUpdateFeedService, EnturTripUpdateFeedService>();
        services.AddSingleton<ITransitReferenceProvider, EnturTransitReferenceProvider>();

        return services;
    }

    private static IServiceCollection AddWorkers(this IServiceCollection services)
    {
        services.AddHostedService<DbWriterWorker>();
        services.AddHostedService<VehicleIngestionWorker>();
        services.AddHostedService<VehicleRetentionWorker>();
        services.AddHostedService<ServiceAlertWorker>();
        services.AddHostedService<TripUpdateWorker>();

        return services;
    }

    private static void ConfigureEnturClient(IServiceProvider provider, HttpClient client)
    {
        var options = provider.GetRequiredService<IOptions<EnturOptions>>().Value;

        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        client.DefaultRequestHeaders.TryAddWithoutValidation(EnturOptions.ClientNameHeader, options.ClientName);
    }

    private static SocketsHttpHandler CreateEnturHandler() => new()
    {
        AutomaticDecompression = DecompressionMethods.All,
        PooledConnectionLifetime = PooledConnectionLifetime
    };
}
