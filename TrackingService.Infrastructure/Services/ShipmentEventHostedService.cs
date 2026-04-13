using Microsoft.Extensions.Hosting;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Messaging.Consumers;
using Messaging.Events;
using TrackingService.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace TrackingService.Infrastructure.Services;

public class ShipmentEventHostedService : BackgroundService
{
    private readonly IEventConsumer _consumer;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public ShipmentEventHostedService(IEventConsumer consumer, IServiceScopeFactory serviceScopeFactory)
    {
        _consumer = consumer;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Start listening for Shipment events (wildcard)
        ((RabbitMQEventConsumer)_consumer).OnMessageReceivedEvent += HandleShipmentEvents;
        
        await _consumer.StartListeningAsync("tracking_queue", "shipment.#");

        // Keep the service running
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task HandleShipmentEvents(string message)
    {
        try
        {
            using (var jsonDoc = JsonDocument.Parse(message))
            {
                var root = jsonDoc.RootElement;
                
                // If it has 'NewStatus', it's a ShipmentStatusChangedEvent
                if (root.TryGetProperty("NewStatus", out _) || root.TryGetProperty("newStatus", out _))
                {
                    var statusEvent = JsonSerializer.Deserialize<ShipmentStatusChangedEvent>(message, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (statusEvent != null && !string.IsNullOrEmpty(statusEvent.TrackingNumber))
                    {
                        using (var scope = _serviceScopeFactory.CreateScope())
                        {
                            var trackingService = scope.ServiceProvider.GetRequiredService<ITrackingService>();
                            await trackingService.AddTrackingEventInternal(statusEvent.TrackingNumber, statusEvent.NewStatus);
                            Console.WriteLine($"✓ Tracking updated for Shipment {statusEvent.TrackingNumber} to {statusEvent.NewStatus}");
                        }
                    }
                }
                else
                {
                    // Otherwise assume it's a ShipmentCreatedEvent
                    var shipmentEvent = JsonSerializer.Deserialize<ShipmentCreatedEvent>(message, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (shipmentEvent != null)
                    {
                        using (var scope = _serviceScopeFactory.CreateScope())
                        {
                            var trackingService = scope.ServiceProvider.GetRequiredService<ITrackingService>();
                            await trackingService.AddTrackingEventInternal(
                                shipmentEvent.TrackingNumber ?? shipmentEvent.ShipmentId.ToString(),
                                "Created"
                            );
                            Console.WriteLine($"✓ Tracking created for Shipment {shipmentEvent.TrackingNumber ?? shipmentEvent.ShipmentId.ToString()}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Error handling shipment event: {ex.Message}");
        }
    }
}
