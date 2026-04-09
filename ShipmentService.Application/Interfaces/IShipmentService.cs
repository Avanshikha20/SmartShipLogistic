using ShipmentService.Application.DTOs;
using ShipmentService.Domain.Entities;

namespace ShipmentService.Application.Interfaces
{
    public interface IShipmentService
    {
        Task<string> CreateShipment(CreateShipmentDto request, string userEmail);

        Task<Shipment> GetShipmentById(int id);
        Task<List<Shipment>> GetAllShipments();
        Task<List<Shipment>> GetMyShipments(string userEmail);
    }
}