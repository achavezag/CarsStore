using CS.Application.DTOs.Make;
using CS.Domain.Entities;
using CS.Domain.Repositories;

namespace CS.Application.UseCases.Makes;

public class AddMakeUseCase
{
    private readonly IMakeRepository _makeRepository;

    public AddMakeUseCase(IMakeRepository makeRepository)
    {
        _makeRepository = makeRepository;
    }

    public async Task<MakeResponseDto> ExecuteAsync(MakeRequestDto request)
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