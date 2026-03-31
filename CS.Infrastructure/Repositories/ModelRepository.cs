using CS.Application.DTOs.Model;
using CS.Domain.Entities;
using CS.Domain.Repositories;
using CS.Infrastructure.Data;
using Dapper;

namespace CS.Infrastructure.Repositories;

public class ModelRepository : IModelRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ModelRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Model>> GetAllAsync(Guid? makeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Model
            WHERE (@MakeId IS NULL OR MakeId = @MakeId)
        """;

        return await connection.QueryAsync<Model>(
            sql,
            new { MakeId = makeId });
    }

    public async Task<Model?> GetByIdAsync(Guid? id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Model
            WHERE Id = @Id
        """;

        return await connection.QueryFirstOrDefaultAsync<Model>(
            sql, new { Id = id });
    }

    public async Task CreateAsync(Model model)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            INSERT INTO Model (Id, MakeId, Name, Factor)
            VALUES (@Id, @MakeId, @Name, @Factor)
        """;

        await connection.ExecuteAsync(sql, model);
    }
}