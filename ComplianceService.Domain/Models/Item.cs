namespace ComplianceService.Domain.Models;

public class Item
{
    public Guid Id { get; set; }
    public Guid BatchId { get; set; }
    public required string Name { get; set; }
}