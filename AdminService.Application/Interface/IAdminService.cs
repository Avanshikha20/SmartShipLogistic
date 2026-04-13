using AdminService.Domain.Entities;

namespace AdminService.Application.Interfaces
{
    public interface IAdminService
    {
        Task<object> GetDashboard(string token);
        Task<string> ResolveShipment(int shipmentId, string token);
        Task<object> GetAll(string token);
        Task<dynamic> GetReports(string token);
    }
}