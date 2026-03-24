using CS.Application.DTOs.Cars;
using CS.Domain.Repositories;

namespace CS.Application.UseCases.Cars;

public class GetCarsInStockUseCase
{
    private readonly ICarRepository _carRepository;

    public GetCarsInStockUseCase(ICarRepository carRepository)
    {
        _carRepository = carRepository;
    }

    public async Task<IEnumerable<CarDto>> ExecuteAsync()
    {
        var cars = await _carRepository.GetInStockAsync();

        return cars.Select(
            c => new CarDto
            {
                Id = c.Id,
                Year = c.Year,
                Color = c.Color,
                Mileage = c.Mileage,
                Status = c.Status.ToString()
            }
        );
    }
}