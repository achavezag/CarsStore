using CS.Application.DTOs.Model;
using CS.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModelController : ControllerBase
{
    private readonly IModelService _modelService;

    public ModelController(IModelService modelService)
    {
        _modelService = modelService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ModelResponseDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ModelResponseDto>> Create(ModelRequestDto request)
    {
        var result = await _modelService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ModelResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModelResponseDto>> GetById(Guid id)
    {
        var result = await _modelService.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ModelResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ModelResponseDto>>> GetAll([FromQuery] Guid? makeId)
    {
        var result = await _modelService.GetAllAsync(makeId);
        return Ok(result);
    }


}