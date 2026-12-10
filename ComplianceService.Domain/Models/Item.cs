namespace ComplianceService.Domain.Models;

public class Item : BaseEntity
{
    public Guid BatchId { get; set; }
    public required string Name { get; set; }
}