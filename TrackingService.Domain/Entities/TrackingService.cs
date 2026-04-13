using System.Text.Json.Serialization;

namespace TrackingService.Domain.Entities
{
    public class TrackingEvent
    {
        [JsonIgnore]
        public int Id { get; set; }

        [JsonPropertyName("shipmentId")]
        public string TrackingNumber { get; set; }

        public string Status { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}