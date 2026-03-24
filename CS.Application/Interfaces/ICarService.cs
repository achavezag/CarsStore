using CS.Domain.Entities;

namespace CS.Application.Interfaces;

public interface ICarService
{
    Task CreateCarAsync(Car car);
    Task MarkAsSoldAsync(Guid id);
}