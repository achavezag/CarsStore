using CS.Domain.Entities;

namespace CS.Domain.Repositories;

public interface IUserRepository
{
    Task CreateAsync(User user);
    Task<User?> GetByEmailAsync(string email);
}