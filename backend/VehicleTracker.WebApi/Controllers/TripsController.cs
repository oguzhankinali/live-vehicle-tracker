using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Controllers;

[ApiController]
[Route("api/trips")]
public sealed class TripsController(ITripProgressService progressService) : ControllerBase
{
    /// <summary>Current delay and next stops. Answers 404 when that run of the trip has no realtime data.</summary>
    [HttpGet("{tripId}/progress")]
    [ProducesResponseType<TripProgressDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TripProgressDto>> GetProgress(
        string tripId,
        DateOnly? serviceDate,
        CancellationToken cancellationToken) =>
        await progressService.GetAsync(tripId, serviceDate, cancellationToken) is { } progress ? progress : NotFound();
}
