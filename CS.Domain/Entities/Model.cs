namespace CS.Domain.Entities;

public class Model
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public Guid MakeId { get; set; }
    public decimal Factor { get; set; }
}