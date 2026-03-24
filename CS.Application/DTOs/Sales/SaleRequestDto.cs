namespace CS.Application.DTOs.Sales;

public class SaleRequestDto
{
    public Guid CarId { get; set; }
    public decimal SalePrice { get; set; }
    public Guid UserId { get; set; }
    public string? Description { get; set; }
}