using AdminService.Application.Interfaces;

namespace AdminService.Infrastructure.Services
{
    public class AdminServices : IAdminService
    {
        public Task<object> GetDashboard()
        {
            var data = new
            {
                TotalShipments = 100,
                Delivered = 60,
                InTransit = 40
            };

            return Task.FromResult((object)data);
        }

        public Task<string> ResolveShipment(int shipmentId)
        {
            return Task.FromResult($"Shipment {shipmentId} resolved");
        }
    }
}