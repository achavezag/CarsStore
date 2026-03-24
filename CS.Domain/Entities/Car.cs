using CS.Domain.Enums;

namespace CS.Domain.Entities;

public class Car
{
    public Guid Id { get; set; }
    public Guid MakeId { get; set; }
    public Guid ModelId { get; set; }
    public int Year { get; set; }
    public string Color { get; set; } = default!;
    public int Mileage { get; set; }
    public CarStatus Status { get; set; }
    public Guid CreatedMovementId { get; set; }
    public DateTime CreatedAt { get; set; }
}