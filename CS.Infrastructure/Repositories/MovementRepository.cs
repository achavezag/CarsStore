using CS.Domain.Entities;
using CS.Domain.Repositories;
using CS.Infrastructure.Data;
using Dapper;
using System.Data;

namespace CS.Infrastructure.Repositories;

public class MovementRepository : IMovementRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public MovementRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // public async Task CreatePurchaseAsync(
    //     Movement movement,
    //     IEnumerable<MovementDetail> details,
    //     IEnumerable<Car> cars)
    // {
    //     using var connection = _connectionFactory.CreateConnection();
    //     connection.Open();

    //     using var transaction = connection.BeginTransaction();

    //     try
    //     {
    //         // 1️⃣ Insert Movement
    //         await connection.ExecuteAsync(
    //             "spMovement_Create",
    //             new
    //             {
    //                 movement.Id,
    //                 movement.Type,
    //                 movement.Date,
    //                 movement.Total,
    //                 movement.Description,
    //                 movement.CreatedAt
    //                 //movement.UserId,
    //             },
    //             transaction,
    //             commandType: CommandType.StoredProcedure);

    //         // 2️⃣ Insert Cars
    //         foreach (var car in cars)
    //         {
    //             await connection.ExecuteAsync(
    //                 "spCar_Create",
    //                 new
    //                 {
    //                     car.Id,
    //                     car.MakeId,
    //                     car.ModelId,
    //                     car.Year,
    //                     car.Color,
    //                     car.Mileage,
    //                     car.Status,
    //                     car.CreatedMovementId,
    //                     car.CreatedAt
    //                 },
    //                 transaction,
    //                 commandType: CommandType.StoredProcedure);
    //         }

    //         // 3️⃣ Insert MovementDetails
    //         foreach (var detail in details)
    //         {
    //             await connection.ExecuteAsync(
    //                 "spMovementDetail_Create",
    //                 new
    //                 {
    //                     detail.Id,
    //                     detail.MovementId,
    //                     detail.CarId,
    //                     detail.UnitPrice
    //                 },
    //                 transaction,
    //                 commandType: CommandType.StoredProcedure);
    //         }

    //         transaction.Commit();
    //     }
    //     catch
    //     {
    //         transaction.Rollback();
    //         throw;
    //     }
    // }

    public async Task CreatePurchaseAsync(
    Movement movement,
    IEnumerable<MovementDetail> details,
    IEnumerable<Car> cars)
    {
        using var connection = _connectionFactory.CreateConnection();

        var table = new DataTable();

        table.Columns.Add("CarId", typeof(Guid));
        table.Columns.Add("MakeId", typeof(Guid));
        table.Columns.Add("ModelId", typeof(Guid));
        table.Columns.Add("Year", typeof(int));
        table.Columns.Add("Color", typeof(string));
        table.Columns.Add("Mileage", typeof(int));
        table.Columns.Add("UnitPrice", typeof(decimal));

        var detailMap = details.ToDictionary(d => d.CarId);

        foreach (var car in cars)
        {
            var detail = detailMap[car.Id];

            table.Rows.Add(
                car.Id,
                car.MakeId,
                car.ModelId,
                car.Year,
                car.Color,
                car.Mileage,
                detail.UnitPrice
            );
        }

        var parameters = new DynamicParameters();

        parameters.Add("@MovementId", movement.Id);
        parameters.Add("@Date", movement.Date);
        parameters.Add("@Description", movement.Description);
        parameters.Add("@CreatedAt", movement.CreatedAt);

        parameters.Add(
            "@Cars",
            table.AsTableValuedParameter("PurchaseCarTableType")
        );

        await connection.ExecuteAsync(
            "dbo.spPurchase_Create",
            parameters,
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task CreateSaleAsync(
        Movement movement,
        MovementDetail detail,
        Guid carId
    )
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            // Insert movement
            await connection.ExecuteAsync(
                "spMovement_Create",
                new
                {
                    movement.Id,
                    movement.Type,
                    movement.Date,
                    movement.Total,
                    movement.Description,
                    movement.CreatedAt
                    // movement.UserId
                },
                transaction,
                commandType: CommandType.StoredProcedure);

            // Insert detail
            await connection.ExecuteAsync(
                "spMovementDetail_Create",
                new
                {
                    detail.Id,
                    detail.MovementId,
                    detail.CarId,
                    detail.UnitPrice
                },
                transaction,
                commandType: CommandType.StoredProcedure);

            // Update car status
            await connection.ExecuteAsync(
                "spCar_MarkAsSold",
                new
                {
                    CarId = carId
                },
                transaction,
                commandType: CommandType.StoredProcedure);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}