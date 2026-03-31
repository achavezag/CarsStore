namespace CS.Application.DTOs.Model;

public class ModelRequestDto
{
    public Guid MakeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Factor { get; set; }
}