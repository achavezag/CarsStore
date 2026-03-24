using CS.Domain.Entities;

namespace CS.Domain.Repositories;

public interface IMovementRepository
{
    Task CreatePurchaseAsync(
        Movement movement,
        IEnumerable<MovementDetail> details,
        IEnumerable<Car> cars);

    Task CreateSaleAsync(
        Movement movement,
        MovementDetail detail,
        Guid carId);

    // Task<Movement?> GetByIdAsync(Guid id);

    // Task<IEnumerable<Movement>> GetAllAsync();
}