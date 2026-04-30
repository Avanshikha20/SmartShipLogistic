using ChatAssistantService.API.Models;

namespace ChatAssistantService.API.Services;

public interface IChatAssistantService
{
    Task<ChatMessageResponse> ProcessMessageAsync(string userId, string message, CancellationToken cancellationToken);
    Task<List<ShipmentSummary>> GetUserShipmentsAsync(string userId, CancellationToken cancellationToken);
}
