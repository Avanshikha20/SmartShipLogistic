using MassTransit;
using Shared.Models;
using System;
using ShipmentService.Core.Entities;

namespace ShipmentService.API.Sagas;

public class ShipmentBookingStateMachine : MassTransitStateMachine<ShipmentBookingState>
{
    public State Processing { get; private set; } = null!;
    public State Completed { get; private set; } = null!;
    public State Faulted { get; private set; } = null!;

    public Event<IPaymentCompleted> PaymentCompletedEvent { get; private set; } = null!;
    public Event<IShipmentStatusUpdated> ShipmentStatusUpdatedEvent { get; private set; } = null!;

    public ShipmentBookingStateMachine()
    {
        InstanceState(x => x.CurrentState);

        Event(() => PaymentCompletedEvent, x => x.CorrelateById(m => m.Message.ShipmentId));
        Event(() => ShipmentStatusUpdatedEvent, x => x.CorrelateById(m => m.Message.ShipmentId));

        Initially(
            When(PaymentCompletedEvent)
                .Then(context =>
                {
                    context.Saga.ShipmentId = context.Message.ShipmentId;
                    context.Saga.TransactionId = context.Message.TransactionId;
                    context.Saga.Amount = context.Message.Amount;
                    context.Saga.CreatedAt = DateTime.UtcNow;
                })
                .Publish(context => (IUpdateShipmentStatus)new UpdateShipmentStatusMessage
                {
                    ShipmentId = context.Message.ShipmentId,
                    Status = "Booked"
                })
                .TransitionTo(Processing)
        );

        During(Processing,
            When(ShipmentStatusUpdatedEvent)
                .Then(context =>
                {
                    context.Saga.UpdatedAt = DateTime.UtcNow;
                    Console.WriteLine($"Saga Completed for Shipment {context.Saga.ShipmentId}");
                })
                .TransitionTo(Completed)
        );
        
        // In a real scenario, we'd also handle Faults here, 
        // e.g., if UpdateShipmentStatus fails, we transition to Faulted and Publish IRefundPayment.
    }

    class UpdateShipmentStatusMessage : IUpdateShipmentStatus
    {
        public Guid ShipmentId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
