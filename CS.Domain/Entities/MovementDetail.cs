namespace CS.Domain.Entities;

public class MovementDetail
{
    public Guid Id { get; set; }
    public Guid MovementId { get; set; }
    public Guid CarId { get; set; }
    public decimal UnitPrice { get; set; }
}