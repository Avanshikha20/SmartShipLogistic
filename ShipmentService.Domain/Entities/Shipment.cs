using System.Text.Json.Serialization;

namespace ShipmentService.Domain.Entities
{
    public class Shipment
    {
        [JsonIgnore]
        public int Id { get; set; }

        public string UserEmail { get; set; }

        public string Status { get; set; } = "Created";
        
        [JsonPropertyName("shipmentId")]
        public string TrackingNumber { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public Address SenderAddress { get; set; }

        public Address ReceiverAddress { get; set; }

        public Package Package { get; set; }
    }
}