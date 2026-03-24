using CS.Application.DTOs.Sales;
using CS.Domain.Entities;
using CS.Domain.Enums;
using CS.Domain.Repositories;

namespace CS.Application.UseCases.Sales;

public class CreateSaleUseCase
{
    private readonly ICarRepository _carRepository;
    private readonly IMovementRepository _movementRepository;

    public CreateSaleUseCase(
        ICarRepository carRepository,
        IMovementRepository movementRepository)
    {
        _carRepository = carRepository;
        _movementRepository = movementRepository;
    }

    public async Task<Guid> ExecuteAsync(SaleRequestDto request)
    {
        var car = await _carRepository.GetByIdAsync(request.CarId);

        if (car == null)
            throw new Exception("Car not found");

        if (car.Status != CarStatus.InStock)
            throw new Exception("Car not available");

        var movementId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var movement = new Movement
        {
            Id = movementId,
            Type = MovementType.Sale,
            Date = now,
            Description = request.Description,
            CreatedAt = now,
            Total = request.SalePrice
            //UserId = request.UserId,
        };

        var detail = new MovementDetail
        {
            Id = Guid.NewGuid(),
            MovementId = movementId,
            CarId = request.CarId,
            UnitPrice = request.SalePrice
        };

        await _movementRepository.CreateSaleAsync(movement, detail, request.CarId);

        await _carRepository.UpdateStatusAsync(request.CarId, CarStatus.Sold);

        return movementId;
    }
}