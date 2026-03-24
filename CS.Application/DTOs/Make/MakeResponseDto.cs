namespace CS.Application.DTOs.Make;

public class MakeResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal Factor { get; set; }
}