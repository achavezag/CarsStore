using CS.Application.DTOs.Purchases;
using CS.Application.UseCases.Purchases;
using Microsoft.AspNetCore.Mvc;

namespace CS.WebAPI.Controllers;

[ApiController]
[Route("api/purchases")]
[ProducesResponseType(typeof(PurchaseResponseDto), StatusCodes.Status200OK)]
public class PurchasesController : ControllerBase
{
    private readonly CreatePurchaseUseCase _createPurchaseUseCase;

    public PurchasesController(CreatePurchaseUseCase createPurchaseUseCase)
    {
        _createPurchaseUseCase = createPurchaseUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<PurchaseResponseDto>> CreatePurchase(PurchaseRequestDto request)
    {
        var result = await _createPurchaseUseCase.ExecuteAsync(request);

        return Ok(result);
    }
}