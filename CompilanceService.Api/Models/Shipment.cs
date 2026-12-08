namespace CompilanceService.Api.Models;

public class Shipment
{
    public Guid ShipmentId { get; set; }
    public float Temperature { get; set; }
    public DateTime TimeRecorded { get; set; }
    
}