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
        var line = new LineReferenceDto("VKT:Line:54", "54", "Kaldnes-Skallev", "bus", "Tide");
        _provider.GetLineAsync("VKT:Line:54", Arg.Any<CancellationToken>()).Returns(line);

        var result = await new VehicleReferenceService(_provider)
            .GetAsync(new VehicleReferenceRequest(RouteId: "VKT:Line:54"));

        Assert.Equal(new VehicleReferenceDto(line, null, null), result);
        await _provider.DidNotReceiveWithAnyArgs().GetStopAsync(default!, default);
        await _provider.DidNotReceiveWithAnyArgs().GetTripAsync(default!, default);
    }
}
