using CS.Application.DTOs.Make;
using CS.Application.Interfaces;
using CS.Domain.Repositories;

namespace CS.Application.Services;

public class MakeService : IMakeService
{
    private readonly IMakeRepository _makeRepository;

    public MakeService(IMakeRepository makeRepository)
    {
        _makeRepository = makeRepository;
    }

    public async Task<IEnumerable<MakeResponseDto>> GetAllMakesAsync()
    {
        var makes = await _makeRepository.GetAllAsync();

        return makes.Select(m => new MakeResponseDto
        {
            Id = m.Id,
            Name = m.Name,
            Country = m.Country,
            Factor = m.Factor
        });
    }
}