using TrackingService.Domain.Entities;

namespace TrackingService.Application.Interfaces
{
    public interface ITrackingService
    {
        Task<List<TrackingEvent>> GetTracking(string trackingNumber);
        Task<string> AddTrackingEvent(string trackingNumber, string status);
        Task<string> AddTrackingEventInternal(string trackingNumber, string status); // Used by consumers (no RabbitMQ publish)

        Task<string> UploadDocument(string trackingNumber, string fileName);
        Task<DeliveryProof> GetDeliveryProof(string trackingNumber);
        Task<string> UploadDeliveryProof(string trackingNumber, string proofImagePath);
    }
}