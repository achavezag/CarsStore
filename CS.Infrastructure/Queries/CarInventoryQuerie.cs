using CS.Application.DTOs.Cars;
using CS.Domain.Enums;
using CS.Application.Queries;
using CS.Infrastructure.Data;
using Dapper;
using CS.Application.DTOs.Purchases;

namespace CS.Infrastructure.Queries;

public class CarInventoryQuery : ICarInventoryQuery
{
    private readonly DbConnectionFactory _connectionFactory;

    public CarInventoryQuery(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<CarInventoryDto>> GetCarsInStockAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
        SELECT
            c.Id,
            mk.Name AS Make,
            md.Name AS Model,
            c.Year,
            c.Color,
            c.Mileage,
            d.UnitPrice AS PurchasePrice
        FROM Car c
        INNER JOIN Make mk ON mk.Id = c.MakeId
        INNER JOIN Model md ON md.Id = c.ModelId
        INNER JOIN MovementDetail d ON d.CarId = c.Id
        INNER JOIN Movement m ON m.Id = d.MovementId
        WHERE c.Status = @Status
        AND m.Type = @PurchaseType
        """;

        return await connection.QueryAsync<CarInventoryDto>(
            sql,
            new
            {
                Status = CarStatus.InStock,
                PurchaseType = MovementType.Purchase
            });
    }

    public async Task<CarInventoryDto?> GetCarByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
        SELECT
            c.Id,
            mk.Name AS Make,
            md.Name AS Model,
            c.Year,
            c.Color,
            c.Mileage,
            d.UnitPrice AS PurchasePrice
        FROM Car c
        INNER JOIN Make mk ON mk.Id = c.MakeId
        INNER JOIN Model md ON md.Id = c.ModelId
        INNER JOIN MovementDetail d ON d.CarId = c.Id
        INNER JOIN Movement m ON m.Id = d.MovementId
        WHERE c.Id = @Id
        """;

        return await connection.QueryFirstOrDefaultAsync<CarInventoryDto>(
            sql,
            new { Id = id });
    }

    public async Task<IEnumerable<PurchaseCarResponseDto>> GetCarsByMovementAsync(Guid movementId)
    {
        var sql = @"
        SELECT
            c.Id AS CarId,
            mk.Name AS Make,
            md.Name AS Model,
            c.Year,
            c.Color,
            c.Mileage,
            d.UnitPrice AS PurchasePrice
        FROM Car c
        JOIN MovementDetail d ON d.CarId = c.Id
        JOIN Make mk ON mk.Id = c.MakeId
        JOIN Model md ON md.Id = c.ModelId
        WHERE c.CreatedMovementId = @movementId";

        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<PurchaseCarResponseDto>(
            sql,
            new { movementId });
    }
}