using CS.Domain.Entities;
using CS.Domain.Enums;
using CS.Domain.Repositories;
using CS.Infrastructure.Data;
using Dapper;

namespace CS.Infrastructure.Repositories;

public class CarRepository : ICarRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public CarRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Car?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Car
            WHERE Id = @Id
        """;

        return await connection.QueryFirstOrDefaultAsync<Car>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Car>> GetInStockAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Car
        """;

        return await connection.QueryAsync<Car>(sql);
    }

    public async Task<IEnumerable<Car>> GetByMakeAsync(Guid makeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Car
            WHERE MakeId = @MakeId
        """;

        return await connection.QueryAsync<Car>(sql, new { MakeId = makeId });
    }

    public async Task CreateAsync(Car car)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            INSERT INTO Car
            (
                Id,
                MakeId,
                ModelId,
                Year,
                Color,
                Mileage,
                Status,
                CreatedMovementId,
                CreatedAt
            )
            VALUES
            (
                @Id,
                @MakeId,
                @ModelId,
                @Year,
                @Color,
                @Mileage,
                @Status,
                @CreatedMovementId,
                @CreatedAt
            )
        """;

        await connection.ExecuteAsync(sql, car);
    }

    public async Task UpdateStatusAsync(Guid carId, CarStatus status)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            UPDATE Car
            SET Status = @Status
            WHERE Id = @CarId
        """;

        await connection.ExecuteAsync(sql, new { CarId = carId, Status = status });
    }
}