namespace VehicleTracker.IntegrationTests;

/// <summary>All integration tests share one API and one database container.</summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<TrackerApiFactory>
{
    public const string Name = "api";
}
