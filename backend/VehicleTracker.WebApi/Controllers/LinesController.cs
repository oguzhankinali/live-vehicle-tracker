using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Controllers;

[ApiController]
[Route("api/lines")]
public sealed class LinesController(ITransitReferenceProvider references) : ControllerBase
{
    /// <summary>
    /// Number, name and operator of every line. Vehicles and alerts only carry the line identifier.
    /// Answers 503 while Entur cannot be reached and nothing is cached.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<LineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<IReadOnlyList<LineDto>>> GetAll(CancellationToken cancellationToken) =>
        await references.GetLinesAsync(cancellationToken) is { } lines
            ? Ok(lines.Values)
            : Problem(statusCode: StatusCodes.Status503ServiceUnavailable);
}
