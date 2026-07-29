using CS.Domain.Entities;
using CS.Domain.Repositories;
using CS.Infrastructure.Data;
using Dapper;

namespace CS.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UserRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task CreateAsync(User user)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            INSERT INTO Users (Id, Email, Name, Surname, PasswordHash, RoleId)
            VALUES (@Id, @Email, @Name, @Surname, @PasswordHash, @RoleId)
        """;

        await connection.ExecuteAsync(sql, user);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();

        var sql = """
            SELECT *
            FROM Users
            WHERE Email = @Email
        """;

        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }
}