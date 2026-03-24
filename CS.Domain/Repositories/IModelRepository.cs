using CS.Domain.Entities;

namespace CS.Domain.Repositories;

public interface IModelRepository
{
    Task<IEnumerable<Model>> GetByMakeIdAsync(Guid makeId);

    // Task<Model?> GetByIdAsync(Guid id);
}