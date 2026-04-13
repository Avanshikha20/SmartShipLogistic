namespace TrackingService.Domain.Entities
{
    public class DeliveryProof
    {
        public int Id { get; set; }

        public string TrackingNumber { get; set; }

        public string ProofImagePath { get; set; }
    }
}