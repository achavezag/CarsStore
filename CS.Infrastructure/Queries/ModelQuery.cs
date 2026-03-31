using CS.Application.DTOs.Model;
using CS.Application.Queries;
using CS.Infrastructure.Data;
using Dapper;

namespace CS.Infrastructure.Queries;

public class ModelQuery : IModelQuery
{
    private readonly DbConnectionFactory _connectionFactory;

    public ModelQuery(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ModelResponseDto?>> GetAllAsync(Guid? makeId)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT
                m.Id,
                m.MakeId,
                mk.Name AS Make,
                m.Name,
                m.Factor
            FROM Model m
            INNER JOIN Make mk ON mk.Id = m.MakeId
            WHERE (@MakeId IS NULL OR m.MakeId = @MakeId)
            ORDER BY mk.Name, m.Name
        """;

        return await connection.QueryAsync<ModelResponseDto>(
            sql,
            new { MakeId = makeId });
    }

    public async Task<ModelResponseDto?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT
                m.Id,
                m.MakeId,
                mk.Name AS Make,
                m.Name,
                m.Factor
            FROM Model m
            INNER JOIN Make mk ON mk.Id = m.MakeId
            WHERE m.Id = @Id
        """;

        return await connection.QueryFirstOrDefaultAsync<ModelResponseDto>(
            sql,
            new { Id = id });
    }
}