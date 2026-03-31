using CS.Application.DTOs.Make;
using CS.Application.Interfaces;
using CS.Application.UseCases.Makes;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MakeController : ControllerBase
{
    private readonly IMakeService _makeService;

    public MakeController(IMakeService makeService)
    {
        _makeService = makeService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MakeResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MakeResponseDto>>> GetAll()
    {
        var result = await _makeService.GetAllMakesAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MakeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MakeResponseDto>> GetById(Guid id)
    {
        var result = await _makeService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(MakeResponseDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<MakeResponseDto>> Create(MakeRequestDto request)
    {
        var result = await _makeService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result
        );
    }
}