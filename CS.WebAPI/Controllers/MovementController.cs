using CS.Application.DTOs.Movements;
using CS.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/movements")]
public class MovementController : ControllerBase
{
    private readonly IMovementQuery _movementQuery;

    public MovementController(IMovementQuery movementQuery)
    {
        _movementQuery = movementQuery;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MovementResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? type,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo)
    {
        var movements = await _movementQuery.GetAllAsync(type, dateFrom, dateTo);
        return Ok(movements);
    }
}