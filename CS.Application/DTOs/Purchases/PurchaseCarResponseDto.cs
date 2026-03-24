namespace CS.Application.DTOs.Purchases;

public class PurchaseCarResponseDto
{
    public Guid CarId { get; set; }
    public string Make { get; set; } = default!;
    public string Model { get; set; } = default!;
    public int Year { get; set; }
    public string Color { get; set; } = default!;
    public int Mileage { get; set; }
    public decimal PurchasePrice { get; set; }
}