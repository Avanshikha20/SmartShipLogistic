using System;

namespace Messaging.Events;

public class ShipmentStatusChangedEvent
{
    public int ShipmentId { get; set; }
    public string PreviousStatus { get; set; }
    public string NewStatus { get; set; }
    public DateTime ChangedDate { get; set; }
    public string UserEmail { get; set; }
    public string TrackingNumber { get; set; }
}
