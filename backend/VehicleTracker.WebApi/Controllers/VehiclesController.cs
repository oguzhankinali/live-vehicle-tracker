using Microsoft.AspNetCore.Mvc;
using VehicleTracker.Application.Common.Interfaces;
using VehicleTracker.Application.Common.Models;

namespace VehicleTracker.WebApi.Controllers;

[ApiController]
[Route("api/vehicles")]
public sealed class VehiclesController(
    IVehicleQueryService queryService,
    IVehicleHistoryService historyService,
    IVehicleReferenceService referenceService) : ControllerBase
{
    [HttpGet("latest")]
    [ProducesResponseType<IReadOnlyList<VehiclePositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<VehiclePositionDto>>> GetLatest(
        [FromQuery] VehicleSearchRequest request,
        CancellationToken cancellationToken) =>
        Ok(await queryService.SearchAsync(request, cancellationToken));

    [HttpGet("{vehicleId}/history")]
    [ProducesResponseType<PagedResult<VehiclePositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<VehiclePositionDto>>> GetHistory(
        string vehicleId,
        [FromQuery] VehicleHistoryRequest request,
        CancellationToken cancellationToken) =>
        await historyService.GetHistoryAsync(vehicleId, request, cancellationToken);

    [HttpGet("reference")]
    [ProducesResponseType<VehicleReferenceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<VehicleReferenceDto>> GetReference(
        [FromQuery] VehicleReferenceRequest request,
        CancellationToken cancellationToken) =>
        await referenceService.GetAsync(request, cancellationToken);
}
