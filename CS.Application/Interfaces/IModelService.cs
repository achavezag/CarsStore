using CS.Application.DTOs.Model;

namespace CS.Application.Services;

public interface IModelService
{
    Task<ModelResponseDto> CreateAsync(ModelRequestDto request);
    Task<IEnumerable<ModelResponseDto?>> GetAllAsync(Guid? makeId);
    Task<ModelResponseDto?> GetByIdAsync(Guid id);
}