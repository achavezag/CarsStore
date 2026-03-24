namespace CS.Domain.Entities;

public class Make
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Country { get; set; } = default!;
    public decimal Factor { get; set; }
}