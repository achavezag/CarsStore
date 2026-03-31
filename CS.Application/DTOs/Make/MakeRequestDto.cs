namespace CS.Application.DTOs.Make;

public class MakeRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public decimal Factor { get; set; }
}