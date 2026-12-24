namespace VehicleTracker.Infrastructure.Entur.JourneyPlanner;

/// <summary>Entur answers with null in place of a stop it does not know.</summary>
internal sealed record StopsData(IReadOnlyList<StopNode?>? Quays, IReadOnlyList<StopNode?>? StopPlaces);
