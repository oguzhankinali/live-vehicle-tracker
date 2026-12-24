using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleTracker.Infrastructure.Entur.JourneyPlanner;
using VehicleTracker.Infrastructure.Options;

namespace VehicleTracker.Infrastructure.Entur;

public sealed class JourneyPlannerClient(
    HttpClient httpClient,
    IOptions<EnturOptions> options,
    ILogger<JourneyPlannerClient> logger) : IJourneyPlannerClient
{
    public async Task<TData?> QueryAsync<TData>(
        string query,
        object variables,
        CancellationToken cancellationToken = default) where TData : class
    {
        try
        {
            using var response = await httpClient.PostAsJsonAsync(
                options.Value.JourneyPlannerUrl,
                new { query, variables },
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<GraphQlResponse<TData>>(cancellationToken);

            if (body?.Errors is { Count: > 0 } errors)
            {
                logger.LogWarning(
                    "Journey Planner rejected {Query}: {Error}",
                    typeof(TData).Name,
                    errors[0].Message);

                return null;
            }

            return body?.Data;
        }
        catch (Exception exception)
            when (!cancellationToken.IsCancellationRequested
                && exception is HttpRequestException or OperationCanceledException or JsonException)
        {
            logger.LogWarning(exception, "Journey Planner is unavailable for {Query}.", typeof(TData).Name);

            return null;
        }
    }
}
