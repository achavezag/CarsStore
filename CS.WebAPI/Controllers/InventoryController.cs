using CS.Application.DTOs.Cars;
using CS.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly ICarInventoryQuery _inventoryQuery;

    public InventoryController(ICarInventoryQuery inventoryQuery)
    {
        _inventoryQuery = inventoryQuery;
    }

    [HttpGet("cars")]
    [ProducesResponseType(typeof(IEnumerable<CarInventoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CarInventoryDto>>> GetCars()
    {
        var cars = await _inventoryQuery.GetCarsInStockAsync();

        return Ok(cars);
    }
}