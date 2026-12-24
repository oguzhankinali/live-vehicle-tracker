using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Ingestion;
using VehicleTracker.Application.Vehicles;

namespace VehicleTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<IValidator<VehicleHistoryRequest>, VehicleHistoryRequestValidator>();
        services.AddSingleton<IValidator<VehicleReferenceRequest>, VehicleReferenceRequestValidator>();

        services.AddSingleton<ISnapshotChangeDetector, SnapshotChangeDetector>();
        services.AddSingleton<IVehicleIngestionService, VehicleIngestionService>();

        services.AddSingleton<IVehicleQueryService, VehicleQueryService>();
        services.AddScoped<IVehicleHistoryService, VehicleHistoryService>();
        services.AddScoped<IVehicleReferenceService, VehicleReferenceService>();

        return services;
    }
}
