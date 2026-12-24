using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Controllers;

[ApiController]
[Route("api/trips")]
public sealed class TripsController(ITripProgressService progressService) : ControllerBase
{
    /// <summary>Current delay and next stops. Answers 404 when the trip has no realtime data.</summary>
    [HttpGet("{tripId}/progress")]
    [ProducesResponseType<TripProgressDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TripProgressDto>> GetProgress(
        string tripId,
        CancellationToken cancellationToken) =>
        await progressService.GetAsync(tripId, cancellationToken) is { } progress ? progress : NotFound();
}
