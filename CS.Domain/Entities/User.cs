namespace CS.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Surname { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;

    public Guid RoleId { get; set; }
}