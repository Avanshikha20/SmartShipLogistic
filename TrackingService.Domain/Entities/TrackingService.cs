namespace TrackingService.Domain.Entities
{
    public class TrackingEvent
    {
        public int Id { get; set; }

        public int ShipmentId { get; set; }

        public string Status { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}