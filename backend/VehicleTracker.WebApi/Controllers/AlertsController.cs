using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Controllers;

[ApiController]
[Route("api/alerts")]
public sealed class AlertsController(IServiceAlertQueryService alerts) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ServiceAlertDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceAlertDto>>> GetActive(CancellationToken cancellationToken) =>
        Ok(await alerts.GetActiveAsync(cancellationToken));
}
