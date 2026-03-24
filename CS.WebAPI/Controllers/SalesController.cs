using CS.Application.DTOs.Sales;
using CS.Application.UseCases.Sales;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly CreateSaleUseCase _createSaleUseCase;

    public SalesController(CreateSaleUseCase createSaleUseCase)
    {
        _createSaleUseCase = createSaleUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSale(SaleRequestDto request)
    {
        var movementId = await _createSaleUseCase.ExecuteAsync(request);

        return Ok(new { MovementId = movementId });
    }
}