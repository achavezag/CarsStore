using CS.Application.DTOs.Make;
using CS.Application.Interfaces;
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
        var makes = await _makeService.GetAllMakesAsync();
        return Ok(makes);
    }
}