using CS.Domain.Entities;

namespace CS.Domain.Repositories;

public interface IModelRepository
{
    Task CreateAsync(Model model);
    Task<IEnumerable<Model>> GetAllAsync(Guid? makeId);
    Task<Model?> GetByIdAsync(Guid? id);
}