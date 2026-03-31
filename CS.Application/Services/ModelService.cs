using CS.Application.DTOs.Model;
using CS.Application.Queries;
using CS.Domain.Entities;
using CS.Domain.Repositories;

namespace CS.Application.Services;

public class ModelService : IModelService
{
    private readonly IModelRepository _modelRepository;
    private readonly IModelQuery _modelQuery;
    private readonly IMakeRepository _makeRepository;

    public ModelService(IModelRepository modelRepository, IModelQuery modelQuery, IMakeRepository makeRepository)
    {
        _modelRepository = modelRepository;
        _modelQuery = modelQuery;
        _makeRepository = makeRepository;
    }

    public async Task<ModelResponseDto> CreateAsync(ModelRequestDto request)
    {
        var make = await _makeRepository.GetByIdAsync(request.MakeId);

        if (make == null)
            throw new Exception("Make not found");

        var model = new Model
        {
            Id = Guid.NewGuid(),
            MakeId = request.MakeId,
            Name = request.Name,
            Factor = request.Factor
        };

        await _modelRepository.CreateAsync(model);

        var result = await _modelQuery.GetByIdAsync(model.Id);
        return result!;
    }

    public async Task<ModelResponseDto?> GetByIdAsync(Guid id)
    {
        return await _modelQuery.GetByIdAsync(id);
    }

    public async Task<IEnumerable<ModelResponseDto?>> GetAllAsync(Guid? makeId)
    {
        return await _modelQuery.GetAllAsync(makeId);
    }




}