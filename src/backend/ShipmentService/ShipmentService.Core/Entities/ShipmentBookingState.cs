using MassTransit;

namespace ShipmentService.Core.Entities;

public class ShipmentBookingState : SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    
    // The current state of the Saga (e.g. Initial, Processing, Completed, Faulted)
    public int CurrentState { get; set; }

    public Guid ShipmentId { get; set; }
    public Guid? TransactionId { get; set; }
    public decimal? Amount { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
