using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Vehicles;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleQueryServiceTests
{
    private readonly ITransitReferenceProvider _references = Substitute.For<ITransitReferenceProvider>();
    private readonly VehicleQueryService _service;

    public VehicleQueryServiceTests()
    {
        var liveStore = Substitute.For<IVehicleLiveStateStore>();
        liveStore.GetAllLatest().Returns(
        [
            TestVehicles.Create("1001", "VKT:Line:54"),
            TestVehicles.Create("1002", "VKT:Line:54"),
            TestVehicles.Create("1003", "RUT:Line:2"),
            TestVehicles.Create("1004", routeId: null)
        ]);

        _service = new VehicleQueryService(liveStore, _references);
    }

    [Fact]
    public async Task WithoutTerms_ReturnsAllVehiclesWithoutLookingUpLines()
    {
        Assert.Equal(4, (await _service.SearchAsync(new VehicleSearchRequest(null, " "))).Count);
        await _references.DidNotReceiveWithAnyArgs().GetLinesAsync(default);
    }

    [Fact]
    public async Task Search_UsesTheNamesOfTheLines()
    {
        _references.GetLinesAsync(Arg.Any<CancellationToken>()).Returns(new Dictionary<string, LineDto>
        {
            ["RUT:Line:2"] = new("RUT:Line:2", "2", "Skullerud", "metro", "Ruter", "Sporveien")
        });

        var result = await _service.SearchAsync(new VehicleSearchRequest(Search: "ruter"));

        Assert.Equal("1003", Assert.Single(result).VehicleId);
    }

    [Fact]
    public async Task WhenLinesAreUnavailable_SearchStillFindsVehicleNumbers()
    {
        _references.GetLinesAsync(Arg.Any<CancellationToken>()).Returns((IReadOnlyDictionary<string, LineDto>?)null);

        var result = await _service.SearchAsync(new VehicleSearchRequest("VKT:Line:54", "1002"));

        Assert.Equal("1002", Assert.Single(result).VehicleId);
    }
}
