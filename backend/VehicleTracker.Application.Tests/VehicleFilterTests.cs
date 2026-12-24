using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Vehicles;
using VehicleTracker.TestSupport;

namespace VehicleTracker.Application.Tests;

/// <summary>Same cases as matchesFilter.test.ts in the web client.</summary>
public sealed class VehicleFilterTests
{
    private static readonly LineDto Line = new("NOR:Line:12_54", "54", "Bodø - Ålesund", "bus", "Nordland", "Boreal");

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("  ", "  ", true)]
    [InlineData("NOR:Line:12_54", null, true)]
    [InlineData(" nor:line:12_54 ", null, true)]
    [InlineData("54", null, true)]
    [InlineData("5", null, false)]
    [InlineData("NOR:Line:12", null, false)]
    [InlineData(null, "5", true)]
    [InlineData(null, "4", false)]
    [InlineData(null, "bodo", true)]
    [InlineData(null, "ÅLESUND", true)]
    [InlineData(null, "alesund", true)]
    [InlineData(null, "nordland 54", true)]
    [InlineData(null, "nordland 99", false)]
    [InlineData(null, "10", false)]
    [InlineData(null, "7100", true)]
    [InlineData(null, "express", true)]
    [InlineData(null, "missing", false)]
    [InlineData("54", "missing", false)]
    [InlineData("99", "7100", false)]
    public void Matches_FollowsTheSharedRules(string? route, string? search, bool expected)
    {
        var vehicle = TestVehicles.Create("71001", Line.Id, "Express");

        Assert.Equal(expected, VehicleFilter.Matches(vehicle, Line, route, search));
    }

    [Fact]
    public void WithoutLineNames_IdentifiersStillMatch()
    {
        var vehicle = TestVehicles.Create("71001", Line.Id);

        Assert.True(VehicleFilter.Matches(vehicle, line: null, Line.Id, "71001"));
        Assert.False(VehicleFilter.Matches(vehicle, line: null, "54", null));
    }
}
