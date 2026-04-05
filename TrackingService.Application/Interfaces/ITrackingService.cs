using TrackingService.Domain.Entities;

namespace TrackingService.Application.Interfaces
{
    public interface ITrackingService
    {
        Task<List<TrackingEvent>> GetTracking(int shipmentId);
        Task<string> AddTrackingEvent(int shipmentId, string status);

        Task<string> UploadDocument(int shipmentId, string fileName);
        Task<DeliveryProof> GetDeliveryProof(int shipmentId);
    }
}