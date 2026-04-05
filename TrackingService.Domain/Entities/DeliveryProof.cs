namespace TrackingService.Domain.Entities
{
    public class DeliveryProof
    {
        public int Id { get; set; }

        public int ShipmentId { get; set; }

        public string ProofImagePath { get; set; }
    }
}