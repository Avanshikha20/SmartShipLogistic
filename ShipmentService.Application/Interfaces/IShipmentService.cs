using ShipmentService.Application.DTOs;
using ShipmentService.Domain.Entities;

namespace ShipmentService.Application.Interfaces
{
    public interface IShipmentService
    {
        Task<object> CreateShipment(CreateShipmentDto request, string userEmail);

        Task<Shipment> GetShipmentById(int id);
        Task<List<Shipment>> GetAllShipments();
        Task<List<Shipment>> GetMyShipments(string userEmail);
        Task<Shipment> UpdateShipmentStatus(int id, string status);
        Task SyncStatusFromTracking(string trackingNumber, string newStatus);
    }
}