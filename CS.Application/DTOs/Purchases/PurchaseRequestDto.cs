namespace CS.Application.DTOs.Purchases;

public class PurchaseRequestDto
{
    public Guid MakeId { get; set; }
    public List<PurchaseCarDto> Cars { get; set; } = new();
    public string? Description { get; set; }
    // public Guid UserId { get; set; }
}