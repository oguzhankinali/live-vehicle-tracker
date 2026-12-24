using NSubstitute;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;
using VehicleTracker.Application.Vehicles;

namespace VehicleTracker.Application.Tests;

public sealed class VehicleReferenceServiceTests
{
    private readonly ITransitReferenceProvider _provider = Substitute.For<ITransitReferenceProvider>();

    [Fact]
    public async Task OnlyRequestedIdentifiers_AreLookedUp()
    {
        _provider.GetStopNamesAsync(Arg.Any<IReadOnlyCollection<string>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string> { ["NSR:Quay:1"] = "Jernbanetorget" });

        var result = await new VehicleReferenceService(_provider)
            .GetAsync(new VehicleReferenceRequest(StopId: "NSR:Quay:1"));

        Assert.Equal(new VehicleReferenceDto("Jernbanetorget", null), result);
        await _provider.DidNotReceiveWithAnyArgs().GetTripAsync(default!, default);
    }
}
