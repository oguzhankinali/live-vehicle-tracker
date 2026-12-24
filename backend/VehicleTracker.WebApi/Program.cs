using VehicleTracker.Application;
using VehicleTracker.Infrastructure;
using VehicleTracker.Infrastructure.Persistence;
using VehicleTracker.WebApi.Configuration;
using VehicleTracker.WebApi.HealthChecks;
using VehicleTracker.WebApi.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebApiServices(builder.Configuration);

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

app.UseWebApiMiddleware();
app.MapControllers();
app.MapAppHealthChecks();
app.MapHub<VehicleHub>(VehicleHub.Path);

app.Run();
