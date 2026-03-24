using CS.Application.DTOs.Movements;

namespace CS.Application.Queries;

public interface IMovementQuery
{
    Task<IEnumerable<MovementResponseDto>> GetAllAsync(int? type, DateTime? dateFrom, DateTime? dateTo);
}