namespace ComplianceService.Domain.Models;

public class SensorReading : BaseEntity
{
    public Guid ShipmentId { get; set; }
    public required string SensorId { get; set; }
    public DateTime Timestamp { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}