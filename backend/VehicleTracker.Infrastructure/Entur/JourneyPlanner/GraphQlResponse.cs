namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

internal sealed record GraphQlResponse<TData>(TData? Data, IReadOnlyList<GraphQlError>? Errors);
