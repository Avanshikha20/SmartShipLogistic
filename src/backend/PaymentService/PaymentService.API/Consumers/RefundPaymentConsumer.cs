using MassTransit;
using PaymentService.Application.Interfaces;
using Shared.Models;
using Microsoft.EntityFrameworkCore;
using PaymentService.Infrastructure.Data;

namespace PaymentService.API.Consumers;

public class RefundPaymentConsumer : IConsumer<IRefundPayment>
{
    private readonly PaymentDbContext _context;

    public RefundPaymentConsumer(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<IRefundPayment> context)
    {
        var message = context.Message;
        
        var transaction = await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == message.TransactionId);

        if (transaction != null && transaction.Status != "Refunded")
        {
            transaction.Status = "Refunded";
            await _context.SaveChangesAsync();
            
            Console.WriteLine($"Refunded transaction {message.TransactionId} due to: {message.Reason}");
            
            // Publish event that payment was refunded
            await context.Publish<IPaymentRefunded>(new { TransactionId = message.TransactionId });
        }
    }
}
