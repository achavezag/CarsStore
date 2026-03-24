namespace CS.Application.DTOs.Purchases;

public class PurchaseCarDto
{
    public Guid ModelId { get; set; }
    public int Year { get; set; }
    public string Color { get; set; } = default!;
    public int Mileage { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}