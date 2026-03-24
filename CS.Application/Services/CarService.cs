using CS.Application.Interfaces;
using CS.Domain.Entities;
using CS.Domain.Enums;
using CS.Domain.Repositories;

namespace CS.Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;

    public CarService(ICarRepository carRepository)
    {
        _carRepository = carRepository;
    }

    public async Task CreateCarAsync(Car car)
    {
        car.Id = Guid.NewGuid();
        car.CreatedAt = DateTime.UtcNow;
        car.Status = CarStatus.Available;

        await _carRepository.CreateAsync(car);
    }

    public async Task MarkAsSoldAsync(Guid carId)
    {
        var car = await _carRepository.GetByIdAsync(carId);

        if (car == null)
            throw new Exception("Car not found");

        await _carRepository.UpdateStatusAsync(carId, CarStatus.Sold);
    }
}