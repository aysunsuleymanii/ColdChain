namespace ComplianceService.Domain.Models;

public class Shipment : BaseEntity
{
    public Guid Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public required string Source { get; set; }
    public required string Destination { get; set; }
    public List<Batch> Batches { get; set; } = [];
}