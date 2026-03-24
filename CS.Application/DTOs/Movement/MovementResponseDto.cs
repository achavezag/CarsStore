namespace CS.Application.DTOs.Movements;

public class MovementResponseDto
{
    public Guid Id { get; set; }
    public int Type { get; set; }
    public DateTime Date { get; set; }
    public decimal Total { get; set; }
    public string? Description { get; set; }

    public List<MovementDetailDto> Cars { get; set; } = new();
}