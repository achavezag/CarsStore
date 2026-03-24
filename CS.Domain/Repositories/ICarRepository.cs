using CS.Domain.Entities;

namespace CS.Domain.Repositories;

public interface ICarRepository
{
    Task<Car?> GetByIdAsync(Guid id);
    Task<IEnumerable<Car>> GetInStockAsync();
    Task<IEnumerable<Car>> GetByMakeAsync(Guid makeId);
    Task CreateAsync(Car car);
    Task UpdateStatusAsync(Guid carId, Enums.CarStatus status);
}