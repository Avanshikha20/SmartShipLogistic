using Shared.Models;

namespace ChatAssistantService.API.Services;

public interface IShipmentDataService
{
    Task<List<ShipmentDto>> GetUserShipmentsAsync(string userId, CancellationToken cancellationToken);
    Task<ShipmentDto?> GetShipmentByIdAsync(Guid shipmentId, CancellationToken cancellationToken);
}
