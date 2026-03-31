using CS.Application.DTOs.Make;

namespace CS.Application.Interfaces;

public interface IMakeService
{
    Task<IEnumerable<MakeResponseDto>> GetAllMakesAsync();
    Task<MakeResponseDto?> GetByIdAsync(Guid id);
    Task<MakeResponseDto> CreateAsync(MakeRequestDto request);
}