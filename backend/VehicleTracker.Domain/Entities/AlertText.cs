namespace VehicleTracker.Domain.Entities;

/// <summary>One translation. The language is null when the operator did not state it.</summary>
public sealed record AlertText(string Text, string? Language);
