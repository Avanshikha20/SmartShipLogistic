namespace ShipmentService.Domain.Entities
{
    public class Shipment
    {
        public int Id { get; set; }

        public string UserEmail { get; set; }

        public string Status { get; set; } = "Created";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public Address SenderAddress { get; set; }

        public Address ReceiverAddress { get; set; }

        public Package Package { get; set; }
    }
}