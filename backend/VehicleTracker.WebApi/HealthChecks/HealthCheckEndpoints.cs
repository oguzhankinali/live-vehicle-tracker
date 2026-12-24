using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using VehicleTracker.Infrastructure.Persistence;

namespace VehicleTracker.WebApi.HealthChecks;

public static class HealthCheckEndpoints
{
    private const string LivePath = "/health/live";
    private const string ReadyPath = "/health/ready";

    public static IServiceCollection AddAppHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>("database")
            .AddCheck<IngestionHealthCheck>("ingestion");

        return services;
    }

    /// <summary>Live only says the process answers; ready also checks the database and the feed.</summary>
    public static void MapAppHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks(LivePath, new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks(ReadyPath);
    }
}
