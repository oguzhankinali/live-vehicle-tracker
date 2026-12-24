using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Vehicles;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleQueryServiceTests
{
    private readonly VehicleQueryService _service;

    public VehicleQueryServiceTests()
    {
        var liveStore = Substitute.For<IVehicleLiveStateStore>();
        liveStore.GetAllLatest().Returns(
        [
            TestVehicles.Create("1001", "VKT:Line:54"),
            TestVehicles.Create("1002", "VKT:Line:54"),
            TestVehicles.Create("1003", "RUT:Line:2")
        ]);

        _service = new VehicleQueryService(liveStore);
    }

    [Fact]
    public void WithoutFilters_ReturnsAllVehicles()
    {
        Assert.Equal(3, _service.GetLatest().Count);
    }

    [Fact]
    public void Filters_AreApplied()
    {
        var result = _service.GetLatest(route: "Line:54", search: "1002");

        Assert.Equal("1002", Assert.Single(result).VehicleId);
    }
}
