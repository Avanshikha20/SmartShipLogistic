using MassTransit;
using Shared.Models;
using ShipmentService.Application.Services;

namespace ShipmentService.API.Consumers;

public class UpdateShipmentStatusConsumer : IConsumer<IUpdateShipmentStatus>
{
    private readonly IShipmentApplicationService _shipmentService;

    public UpdateShipmentStatusConsumer(IShipmentApplicationService shipmentService)
    {
        _shipmentService = shipmentService;
    }

    public async Task Consume(ConsumeContext<IUpdateShipmentStatus> context)
    {
        var message = context.Message;
        
        try
        {
            await _shipmentService.UpdateShipmentStatusAsync(message.ShipmentId, message.Status);
            Console.WriteLine($"Successfully updated shipment {message.ShipmentId} to {message.Status}");
            
            // Tell Saga we succeeded
            await context.Publish<IShipmentStatusUpdated>(new ShipmentStatusUpdatedMessage
            {
                ShipmentId = message.ShipmentId,
                Status = message.Status
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to update shipment status: {ex.Message}");
            throw; // MassTransit will retry and eventually fault
        }
    }

    class ShipmentStatusUpdatedMessage : IShipmentStatusUpdated
    {
        public Guid ShipmentId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
