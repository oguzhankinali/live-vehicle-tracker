namespace VehicleTracker.Application.Common.Models;

/// <summary>Both terms are optional, see VehicleFilter for the rules.</summary>
public sealed record VehicleSearchRequest(string? Route = null, string? Search = null);
