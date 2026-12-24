namespace VehicleTracker.Infrastructure.Entur;

public interface IJourneyPlannerClient
{
    /// <returns>The data of the response, or null when Entur is unreachable or reports an error.</returns>
    Task<TData?> QueryAsync<TData>(
        string query,
        object variables,
        CancellationToken cancellationToken = default) where TData : class;
}
