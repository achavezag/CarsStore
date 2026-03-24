using CS.Application.DTOs.Model;
using CS.Domain.Repositories;

namespace CS.Application.Services;

public class ModelService : IModelService
{
    private readonly IModelRepository _repository;

    public ModelService(IModelRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ModelResponseDto>> GetModelsByMakeAsync(Guid makeId)
    {
        var models = await _repository.GetByMakeIdAsync(makeId);

        return models.Select(m => new ModelResponseDto
        {
            Id = m.Id,
            MakeId = m.MakeId,
            Name = m.Name,
            Factor = m.Factor
        });
    }
}