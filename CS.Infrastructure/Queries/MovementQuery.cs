using CS.Application.DTOs.Movements;
using CS.Application.Queries;
using CS.Infrastructure.Data;
using Dapper;

namespace CS.Infrastructure.Queries;

public class MovementQuery : IMovementQuery
{
    private readonly DbConnectionFactory _connectionFactory;

    public MovementQuery(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<MovementResponseDto>> GetAllAsync(int? type, DateTime? dateFrom, DateTime? dateTo)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
        SELECT
            m.Id,
            m.Type,
            m.Date,
            m.Total,
            m.Description,

            c.Id AS CarId,
            mk.Name AS Make,
            md.Name AS Model,
            c.Year,
            c.Color,
            d.UnitPrice

        FROM Movement m
        INNER JOIN MovementDetail d ON d.MovementId = m.Id
        INNER JOIN Car c ON c.Id = d.CarId
        INNER JOIN Make mk ON mk.Id = c.MakeId
        INNER JOIN Model md ON md.Id = c.ModelId
        WHERE (@Type IS NULL OR m.Type = @Type)
        AND (@DateFrom IS NULL OR m.Date >= @DateFrom)
        AND (@DateTo IS NULL OR m.Date < @DateTo)
        ORDER BY m.Date DESC
        """;

        var result = await connection.QueryAsync(sql, new
        {
            Type = type,
            DateFrom = dateFrom,
            DateTo = dateTo?.Date.AddDays(1)
        });

        var movements = result
            .GroupBy(m => m.Id)
            .Select(g => new MovementResponseDto
            {
                Id = g.Key,
                Type = g.First().Type,
                Date = g.First().Date,
                Total = g.First().Total,
                Description = g.First().Description,

                Cars = g.Select(x => new MovementDetailDto
                {
                    CarId = x.CarId,
                    Make = x.Make,
                    Model = x.Model,
                    Year = x.Year,
                    Color = x.Color,
                    UnitPrice = x.UnitPrice
                }).ToList()
            });

        return movements;
    }
}