using CS.Application.DTOs.Cars;
using CS.Application.Interfaces;
using CS.Application.Queries;
using CS.Application.Services;
using CS.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarInventoryQuery _inventoryQuery;

    public CarsController(ICarInventoryQuery inventoryQuery)
    {
        _inventoryQuery = inventoryQuery;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CarInventoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CarInventoryDto>>> GetAll()
    {
        var cars = await _inventoryQuery.GetCarsInStockAsync();
        return Ok(cars);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CarInventoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarInventoryDto>> Get(Guid id)
    {
        var cars = await _inventoryQuery.GetCarsInStockAsync();
        var car = cars.FirstOrDefault(c => c.Id == id);

        if (car == null)
            return NotFound();

        return Ok(car);
    }

    /* [HttpPost]
    public async Task<IActionResult> Create(Car car)
    {
        await _carService.CreateCarAsync(car);
        return Ok();
    } */
}