namespace CS.Application.DTOs.Purchases;

public class PurchaseResponseDto
{
    public Guid Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
    public IEnumerable<PurchaseCarResponseDto> Cars { get; set; } = default!;
}