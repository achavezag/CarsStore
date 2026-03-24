using CS.Domain.Enums;

namespace CS.Domain.Entities;

public class Movement
{
    public Guid Id { get; set; }
    public MovementType Type { get; set; }
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    //public Guid UserId { get; set; }
}