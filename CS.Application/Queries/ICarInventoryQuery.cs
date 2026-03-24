using CS.Application.DTOs.Cars;
using CS.Application.DTOs.Purchases;

namespace CS.Application.Queries;

public interface ICarInventoryQuery
{
    Task<IEnumerable<CarInventoryDto>> GetCarsInStockAsync();
    Task<IEnumerable<PurchaseCarResponseDto>> GetCarsByMovementAsync(Guid movementId);
    Task<CarInventoryDto?> GetCarByIdAsync(Guid id);
}