namespace ComplianceService.Domain.Models;

public class SensorReading
{
    public Guid Id { get; set; }
    public Guid ShipmentId { get; set; }
    public required string SensorId { get; set; }
    public DateTime Timestamp { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}