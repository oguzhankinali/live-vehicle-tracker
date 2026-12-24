using VehicleTracker.Infrastructure.Entur;

namespace VehicleTracker.Infrastructure.Tests;

public sealed class LineNamesTests
{
    [Theory]
    [InlineData("Hessa - Myrland", "1", "Hessa - Myrland")]
    [InlineData("FB11 Fredrikstad-Oslo", "FB11", "Fredrikstad-Oslo")]
    [InlineData("HentMeg - Sauda", "HentMeg", "Sauda")]
    [InlineData("1000-meter", "100", "1000-meter")]
    [InlineData("AltafjordXpressen", null, "AltafjordXpressen")]
    [InlineData("n30", "N30", null)]
    [InlineData("100", "100", null)]
    [InlineData(" ", "100", null)]
    [InlineData(null, "100", null)]
    public void RemoveCode_KeepsOnlyWhatTheNumberDoesNotSay(string? name, string? code, string? expected)
    {
        Assert.Equal(expected, LineNames.RemoveCode(name, code));
    }
}
