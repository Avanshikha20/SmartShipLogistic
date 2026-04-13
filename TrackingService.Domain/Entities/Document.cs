namespace TrackingService.Domain.Entities
{
    public class Document
    {
        public int Id { get; set; }

        public string TrackingNumber { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }
    }
}