namespace ComplianceService.Domain.Models;

public class Batch
{
    public Guid Id { get; set; }
    public Guid ShipmentId { get; set; }
    public double MinTemperature { get; set; }
    public double MaxTemperature { get; set; }
    public double MinHumidity { get; set; }
    public double MaxHumidity { get; set; }
    public List<Item> Items { get; set; } = [];
}