using System;

namespace Messaging.Events;

public class ShipmentCreatedEvent
{
    public int ShipmentId { get; set; }
    public string UserEmail { get; set; }
    public string SenderCity { get; set; }
    public string ReceiverCity { get; set; }
    public DateTime CreatedDate { get; set; }
    public string Status { get; set; } = "Created";
    public string TrackingNumber { get; set; }
}
