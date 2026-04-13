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
        public async Task<string> ResolveShipment(int shipmentId, string token)
        {
            await _shipmentClient.ResolveShipment(shipmentId, token);
            return $"Shipment {shipmentId} resolved via Admin";
        }

        // ---------------- REPORTS ----------------
        public async Task<dynamic> GetReports(string token)
        {
            var json = await _shipmentClient.GetAllShipments(token);

            // ShipmentService returns a direct array, not wrapped in an object
            var shipments = JsonSerializer.Deserialize<List<AdminService.Infrastructure.DTOs.ShipmentResponseDto>>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<AdminService.Infrastructure.DTOs.ShipmentResponseDto>();

            var delivered = shipments.Count(s => s.Status == "DELIVERED");
            var failed = shipments.Count(s => s.Status == "FAILED" || s.Status == "CANCELLED");
            var inTransit = shipments.Count(s => s.Status == "IN_TRANSIT" || s.Status == "OUT_FOR_DELIVERY");
            var total = shipments.Count;

            var deliveredPercentage = total > 0 ? Math.Round((decimal)delivered / total * 100, 2) : 0;

            // Generate trends
            var trends = new List<string>();
            if (deliveredPercentage >= 80)
                trends.Add("Excellent delivery rate");
            if (failed > total * 0.1m)
                trends.Add("High failure rate detected");
            if (inTransit > delivered)
                trends.Add("More shipments in transit than delivered");

            var reportsDto = new AdminService.Infrastructure.DTOs.ReportsDto
            {
                TotalShipments = total,
                DeliveredShipments = delivered,
                FailedShipments = failed,
                InTransitShipments = inTransit,
                DeliveredPercentage = deliveredPercentage,
                Trends = trends
            };

            return reportsDto;
        }
    }
}