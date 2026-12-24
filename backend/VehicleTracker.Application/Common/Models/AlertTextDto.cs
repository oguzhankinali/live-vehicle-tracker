using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Application.Common.Models;

public sealed record AlertTextDto(string Text, string? Language)
{
    public static AlertTextDto From(AlertText text) => new(text.Text, text.Language);
}
