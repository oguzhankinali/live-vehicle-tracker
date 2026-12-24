using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Controllers;

[ApiController]
[Route("api/system")]
public sealed class SystemController(ISystemMetricsService metrics) : ControllerBase
{
    [HttpGet("status")]
    [ProducesResponseType<SystemStatusDto>(StatusCodes.Status200OK)]
    public ActionResult<SystemStatusDto> GetStatus() => metrics.GetStatus();
}
