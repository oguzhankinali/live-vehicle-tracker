using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.OpenApi;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.WebApi.ExceptionHandling;
using VehicleTracker.WebApi.HealthChecks;
using VehicleTracker.WebApi.Hubs;
using VehicleTracker.WebApi.Localization;
using VehicleTracker.WebApi.Validation;

namespace VehicleTracker.WebApi.Configuration;

public static class WebApiExtensions
{
    private const string ApiTitle = "Live Vehicle Tracker API";
    private const string ApiVersion = "v1";
    private const string SwaggerEnabledKey = "Swagger:Enabled";
    private const string RequestLimitKey = "RateLimiting:RequestsPerMinute";
    private const int MaxHubMessageBytes = 32 * 1024;

    // Longer than DbWriterWorker's drain timeout and shorter than stop_grace_period in docker-compose.yml.
    private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(40);

    public static IServiceCollection AddWebApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<HostOptions>(options => options.ShutdownTimeout = ShutdownTimeout);

        services.AddControllers(options => options.Filters.Add<RequestValidationFilter>())
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddResponseCompression();
        services.AddLocalization();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(ApiVersion, new OpenApiInfo { Title = ApiTitle, Version = ApiVersion });
            options.SupportNonNullableReferenceTypes();
            options.DescribeAllParametersInCamelCase();
            // Without this a nullable enum loses its "nullable" flag.
            options.UseAllOfToExtendReferenceSchemas();
            options.SchemaFilter<RequireResponsePropertiesFilter>();
        });

        services.AddAppHealthChecks();

        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(configuration.GetAllowedOrigins())
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

        services.AddRequestLimit(configuration);

        services.AddSignalR(options => options.MaximumReceiveMessageSize = MaxHubMessageBytes)
            .AddJsonProtocol(options => options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        services.AddSingleton<SignalRPublisher>();
        services.AddSingleton<IVehiclePublisher>(provider => provider.GetRequiredService<SignalRPublisher>());
        services.AddSingleton<IServiceAlertPublisher>(provider => provider.GetRequiredService<SignalRPublisher>());
        services.AddSingleton<IHubClientRegistry>(provider => provider.GetRequiredService<SignalRPublisher>());

        return services;
    }

    public static WebApplication UseWebApiMiddleware(this WebApplication app)
    {
        // Runs before the exception handler so that error responses are localized too.
        app.UseRequestLocalization(options => options
            .SetDefaultCulture(SupportedCultures.Default)
            .AddSupportedCultures(SupportedCultures.All)
            .AddSupportedUICultures(SupportedCultures.All));

        app.UseExceptionHandler();
        app.UseResponseCompression();
        app.UseCors();
        app.UseRateLimiter();
        app.UseWebSockets(CreateWebSocketOptions(app.Configuration));

        if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>(SwaggerEnabledKey))
        {
            app.UseSwagger();
            app.UseSwaggerUI(options => options.SwaggerEndpoint($"/swagger/{ApiVersion}/swagger.json", ApiTitle));
            app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
        }

        return app;
    }

    /// <summary>Keeps one client from using up the server or the request quota at Entur.</summary>
    private static void AddRequestLimit(this IServiceCollection services, IConfiguration configuration)
    {
        var requestsPerMinute = configuration.GetValue<int>(RequestLimitKey);

        if (requestsPerMinute <= 0)
        {
            throw new InvalidOperationException($"{RequestLimitKey} must be greater than zero.");
        }

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = requestsPerMinute,
                        Window = TimeSpan.FromMinutes(1)
                    }));
        });
    }

    // CORS does not apply to WebSocket handshakes, so the origins are checked here as well.
    private static WebSocketOptions CreateWebSocketOptions(IConfiguration configuration)
    {
        var options = new WebSocketOptions();

        foreach (var origin in configuration.GetAllowedOrigins())
        {
            options.AllowedOrigins.Add(origin);
        }

        return options;
    }
}
