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

    public async Task<IEnumerable<Model>> GetByMakeIdAsync(Guid makeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Model
            WHERE MakeId = @MakeId
        """;

        return await connection.QueryAsync<Model>(sql, new { MakeId = makeId });
    }
}