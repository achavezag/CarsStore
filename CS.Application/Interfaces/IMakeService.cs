using CS.Application.DTOs.Make;

namespace CS.Application.Interfaces;

public interface IMakeService
{
    Task<IEnumerable<MakeResponseDto>> GetAllMakesAsync();
}