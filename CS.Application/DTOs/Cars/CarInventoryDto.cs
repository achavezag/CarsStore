namespace CS.Application.DTOs.Cars;

public class CarInventoryDto
{
    public Guid Id { get; set; }
    public string Make { get; set; } = default!;
    public string Model { get; set; } = default!;
    public int Year { get; set; }
    public string Color { get; set; } = default!;
    public int Mileage { get; set; }
    public decimal PurchasePrice { get; set; }
}
