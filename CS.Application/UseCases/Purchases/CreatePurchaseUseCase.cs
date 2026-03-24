using CS.Application.DTOs.Purchases;
using CS.Application.Queries;
using CS.Domain.Entities;
using CS.Domain.Enums;
using CS.Domain.Repositories;

namespace CS.Application.UseCases.Purchases;

public class CreatePurchaseUseCase
{
    private readonly IMovementRepository _movementRepository;
    private readonly ICarInventoryQuery _inventoryQuery;

    public CreatePurchaseUseCase(IMovementRepository movementRepository, ICarInventoryQuery inventoryQuery)
    {
        _movementRepository = movementRepository;
        _inventoryQuery = inventoryQuery;
    }

    public async Task<PurchaseResponseDto> ExecuteAsync(PurchaseRequestDto request)
    {
        var movementId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var movement = new Movement
        {
            Id = movementId,
            Type = MovementType.Purchase,
            Date = now,
            Description = request.Description,
            CreatedAt = now
            // UserId = request.UserId,
        };

        var cars = new List<Car>();
        var details = new List<MovementDetail>();

        decimal total = 0;

        foreach (var item in request.Cars)
        {
            for (int i = 0; i < item.Quantity; i++)
            {
                var carId = Guid.NewGuid();

                var car = new Car
                {
                    Id = carId,
                    MakeId = request.MakeId,
                    ModelId = item.ModelId,
                    Year = item.Year,
                    Color = item.Color,
                    Mileage = item.Mileage,
                    Status = CarStatus.InStock,
                    CreatedMovementId = movementId,
                    CreatedAt = now
                };

                cars.Add(car);

                var detail = new MovementDetail
                {
                    Id = Guid.NewGuid(),
                    MovementId = movementId,
                    CarId = carId,
                    UnitPrice = item.UnitPrice
                };

                details.Add(detail);

                total += item.UnitPrice;
            }
        }

        movement.Total = total;

        await _movementRepository.CreatePurchaseAsync(
            movement,
            details,
            cars);

        var purchasedCars = await _inventoryQuery.GetCarsByMovementAsync(movementId);

        return new PurchaseResponseDto
        {
            Id = movement.Id,
            Date = movement.Date,
            Total = movement.Total,
            Cars = purchasedCars
        };
    }
}