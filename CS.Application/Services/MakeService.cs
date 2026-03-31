using CS.Application.DTOs.Make;
using CS.Application.Interfaces;
using CS.Domain.Entities;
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

    public async Task<MakeResponseDto?> GetByIdAsync(Guid id)
    {
        var make = await _makeRepository.GetByIdAsync(id);

        if (make == null)
            return null;

        return new MakeResponseDto
        {
            Id = make.Id,
            Name = make.Name,
            Country = make.Country,
            Factor = make.Factor
        };
    }

    public async Task<MakeResponseDto> CreateAsync(MakeRequestDto request)
    {
        var make = new Make
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Country = request.Country,
            Factor = request.Factor
        };

        await _makeRepository.CreateAsync(make);

        return new MakeResponseDto
        {
            Id = make.Id,
            Name = make.Name,
            Country = make.Country,
            Factor = make.Factor
        };
    }
}