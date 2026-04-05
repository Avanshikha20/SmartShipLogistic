using AdminService.Domain.Entities;

namespace AdminService.Application.Interfaces
{
    public interface IAdminService
    {
        Task<object> GetDashboard();
        Task<string> ResolveShipment(int shipmentId);
    }
}