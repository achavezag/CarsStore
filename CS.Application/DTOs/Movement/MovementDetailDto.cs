namespace CS.Application.DTOs.Movements;

public class MovementDetailDto
{
    public Guid CarId { get; set; }
    public string Make { get; set; } = default!;
    public string Model { get; set; } = default!;
    public int Year { get; set; }
    public string Color { get; set; } = default!;
    public decimal UnitPrice { get; set; }
}