using CS.Application.DTOs.Model;

namespace CS.Application.Services;

public interface IModelService
{
    Task<IEnumerable<ModelResponseDto>> GetModelsByMakeAsync(Guid makeId);
}