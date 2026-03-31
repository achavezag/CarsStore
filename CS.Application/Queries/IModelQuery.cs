using CS.Application.DTOs.Model;

namespace CS.Application.Queries;

public interface IModelQuery
{
    Task<IEnumerable<ModelResponseDto?>> GetAllAsync(Guid? makeId);
    Task<ModelResponseDto?> GetByIdAsync(Guid id);
}