using CS.Domain.Entities;
using CS.Domain.Repositories;
using CS.Infrastructure.Data;
using Dapper;

namespace CS.Infrastructure.Repositories;

public class MakeRepository : IMakeRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public MakeRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Make>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Make
        """;

        return await connection.QueryAsync<Make>(sql);
    }

    public async Task<Make?> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Make
            WHERE Id = @Id
        """;

        return await connection.QueryFirstOrDefaultAsync<Make>(sql, new { Id = id });
    }

    public async Task CreateAsync(Make make)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            INSERT INTO Make (Id, Name, Country, Factor)
            VALUES (@Id, @Name, @Country, @Factor)
        """;

        await connection.ExecuteAsync(sql, make);
    }

}