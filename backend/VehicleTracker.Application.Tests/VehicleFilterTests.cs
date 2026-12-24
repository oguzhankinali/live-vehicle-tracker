using VehicleTracker.Application.Vehicles;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

/// <summary>Same cases as matchesFilter.test.ts in the web client.</summary>
public sealed class VehicleFilterTests
{
    [Theory]
    [InlineData(null, null, true)]
    [InlineData("  ", "  ", true)]
    [InlineData("VKT:Line:54", null, true)]
    [InlineData("line:5", null, true)]
    [InlineData(" LINE:54 ", null, true)]
    [InlineData("Line:99", null, false)]
    [InlineData(null, "1001", true)]
    [InlineData(null, "express", true)]
    [InlineData(null, "vkt", true)]
    [InlineData(null, "missing", false)]
    [InlineData("Line:54", "missing", false)]
    [InlineData("Line:99", "1001", false)]
    public void Matches_UsesPartialCaseInsensitiveTerms(string? route, string? search, bool expected)
    {
        var vehicle = TestVehicles.Create("1001", "VKT:Line:54", "Express");

        Assert.Equal(expected, VehicleFilter.Matches(vehicle, route, search));
    }

    [Fact]
    public void VehicleWithoutRoute_DoesNotMatchARouteFilter()
    {
        Assert.False(VehicleFilter.Matches(TestVehicles.Create(routeId: null), "Line", null));
    }
}
