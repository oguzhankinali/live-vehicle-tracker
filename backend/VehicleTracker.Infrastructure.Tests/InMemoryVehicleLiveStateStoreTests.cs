using VehicleTracker.Infrastructure.Persistence;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class InMemoryVehicleLiveStateStoreTests
{
    private static readonly DateTime Now = TestVehicles.Now;

    private readonly InMemoryVehicleLiveStateStore _store = new();

    [Fact]
    public void OlderObservation_DoesNotReplaceANewerOne()
    {
        _store.Update([TestVehicles.Create(observedAt: Now)]);
        _store.Update([TestVehicles.Create(observedAt: Now.AddMinutes(-1))]);

        Assert.Equal(Now, Assert.Single(_store.GetAllLatest()).Timestamp);
    }

    [Fact]
    public void Prune_RemovesOnlyStaleVehicles()
    {
        _store.Update(
        [
            TestVehicles.Create("stale", observedAt: Now.AddHours(-4)),
            TestVehicles.Create("fresh", observedAt: Now)
        ]);

        _store.PruneStaleVehicles(Now.AddHours(-3));

        Assert.Equal("fresh", Assert.Single(_store.GetAllLatest()).VehicleId);
    }

    [Fact]
    public void Prune_KeepsAVehicleThatIsUpdatedAtTheSameTime()
    {
        _store.Update([TestVehicles.Create(observedAt: Now.AddHours(-4))]);

        Parallel.Invoke(
            () => _store.Update([TestVehicles.Create(observedAt: Now)]),
            () => _store.PruneStaleVehicles(Now.AddHours(-3)));

        Assert.Equal(Now, Assert.Single(_store.GetAllLatest()).Timestamp);
    }
}
