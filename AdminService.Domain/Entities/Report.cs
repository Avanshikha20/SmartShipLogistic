namespace AdminService.Domain.Entities
{
    public class Report
    {
        public int Id { get; set; }
        public int TotalShipments { get; set; }
        public int Delivered { get; set; }
        public int InTransit { get; set; }
    }
}