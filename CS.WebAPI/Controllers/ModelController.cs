using CS.Application.DTOs.Model;
using CS.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ModelController : ControllerBase
{
    private readonly IModelService _service;

    public ModelController(IModelService service)
    {
        _service = service;
    }

    [HttpGet("{makeId}")]
    [ProducesResponseType(typeof(IEnumerable<ModelResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ModelResponseDto>>> GetByMake(Guid makeId)
    {
        var models = await _service.GetModelsByMakeAsync(makeId);

        return Ok(models);
    }
}