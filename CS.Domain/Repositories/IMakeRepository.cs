using CS.Domain.Entities;

namespace CS.Domain.Repositories;

public interface IMakeRepository
{
    Task<IEnumerable<Make>> GetAllAsync();
    Task<Make?> GetByIdAsync(Guid id);
    Task CreateAsync(Make make);
}