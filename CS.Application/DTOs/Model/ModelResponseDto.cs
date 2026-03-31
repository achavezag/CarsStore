namespace CS.Application.DTOs.Model;

public class ModelResponseDto
{
    public Guid Id { get; set; }
    public Guid MakeId { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Factor { get; set; }
}