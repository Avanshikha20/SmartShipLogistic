using AdminService.Application.Interfaces;
using AdminService.Infrastructure.Client;
using System.Text.Json; 
using System.Net.Http.Json;
using AdminService.Infrastructure.DTOs;

namespace AdminService.Infrastructure.Services
{
    public class AdminServices : IAdminService
    {
        private readonly ShipmentClient _shipmentClient;

        public AdminServices(ShipmentClient shipmentClient)
        {
            _shipmentClient = shipmentClient;
        }

        // ---------------- DASHBOARD ----------------
        public async Task<object> GetDashboard(string token)
        {

            var json = await _shipmentClient.GetAllShipments(token);

            // Console.WriteLine("RAW JSON: " + json);

           var response = JsonSerializer.Deserialize<object>(json);
           var shipments = JsonSerializer.Deserialize<List<ShipmentDto>>(json,
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });
    return new
{
    TotalShipments = shipments.Count,
    Delivered = shipments.Count(s => s.Status == "Delivered"),
    Created = shipments.Count(s => s.Status == "Created"),
    InTransit = shipments.Count(s =>
        s.Status == "InTransit" || s.Status == "OutForDelivery")
};
        }
        public async Task<object> GetAll(string token)
        {
            var json = await _shipmentClient.GetAllShipments(token);

            // Console.WriteLine("RAW JSON: " + json);

            var response = JsonSerializer.Deserialize<object>(json);
            var shipments = JsonSerializer.Deserialize<List<ShipmentDto>>(json,
     new JsonSerializerOptions
     {
         PropertyNameCaseInsensitive = true
     });
            return shipments;
        }

        // ---------------- RESOLVE ----------------
        public Task<string> ResolveShipment(int shipmentId)
        {
            return Task.FromResult($"Shipment {shipmentId} resolved via Admin");
        }
    }
}