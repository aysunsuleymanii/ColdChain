using ComplianceService.Domain.Enums;

namespace ComplianceService.Domain.Models;


public class Violation
{
    public Guid Id { get; set; }
    public Guid ShipmentId { get; set; }
    public Guid BatchId { get; set; }
    public Guid SensorReadingId { get; set; }
    public ViolationType ViolationType { get; set; }
    public ViolationDirection ViolationDirection { get; set; }
    public double MeasuredValue { get; set; }
    public double Limit { get; set; }
    public DateTime Timestamp { get; set; }
}