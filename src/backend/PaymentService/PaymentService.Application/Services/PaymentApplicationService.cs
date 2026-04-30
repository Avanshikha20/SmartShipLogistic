using Shared.Models;
using PaymentService.Application.Interfaces;
using PaymentService.Core.Entities;
using MassTransit;

namespace PaymentService.Application.Services;

public class PaymentResult
{
    public Guid TransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Warning { get; set; }
}

public interface IPaymentApplicationService
{
    Task<string> CreateRazorpayOrderAsync(Guid shipmentId, decimal amount, CancellationToken cancellationToken = default);
    Task<PaymentResult> VerifyRazorpayPaymentAsync(Guid shipmentId, decimal amount, string orderId, string paymentId, string signature, string token, CancellationToken cancellationToken = default);
    Task<PaymentResult> ProcessPaymentAsync(ProcessPaymentRequest request, string token, CancellationToken cancellationToken = default);
    Task<decimal> GetRevenueAsync(CancellationToken cancellationToken = default);
}

public class PaymentApplicationService : IPaymentApplicationService
{
    private readonly IPaymentRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IRazorpayService _razorpayService;

    public PaymentApplicationService(IPaymentRepository repository, IPublishEndpoint publishEndpoint, IRazorpayService razorpayService)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
        _razorpayService = razorpayService;
    }

    public async Task<string> CreateRazorpayOrderAsync(Guid shipmentId, decimal amount, CancellationToken cancellationToken = default)
    {
        return await _razorpayService.CreateOrderAsync(amount, "INR", shipmentId.ToString());
    }

    public async Task<PaymentResult> VerifyRazorpayPaymentAsync(Guid shipmentId, decimal amount, string orderId, string paymentId, string signature, string token, CancellationToken cancellationToken = default)
    {
        bool isValid = _razorpayService.VerifySignature(orderId, paymentId, signature);

        if (!isValid)
        {
            return new PaymentResult
            {
                Status = "Failed",
                Message = "Payment verification failed. Invalid signature."
            };
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ShipmentId = shipmentId,
            Amount = amount,
            Status = "Completed",
            CreatedAtUtc = DateTime.UtcNow
        };

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            TransactionId = transaction.Id,
            Number = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            IssuedAtUtc = DateTime.UtcNow
        };

        await _repository.AddTransactionAndInvoiceAsync(transaction, invoice, cancellationToken);

        await _publishEndpoint.Publish<IPaymentCompleted>(new
        {
            ShipmentId = shipmentId,
            TransactionId = transaction.Id,
            Amount = amount
        }, cancellationToken);

        return new PaymentResult
        {
            TransactionId = transaction.Id,
            Status = transaction.Status,
            InvoiceNumber = invoice.Number,
            Message = "Payment verified and shipment booked."
        };
    }

    public async Task<PaymentResult> ProcessPaymentAsync(ProcessPaymentRequest request, string token, CancellationToken cancellationToken = default)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            ShipmentId = request.ShipmentId,
            Amount = request.Amount,
            Status = "Completed",
            CreatedAtUtc = DateTime.UtcNow
        };

        var invoice = new Invoice
        {
            Id = Guid.NewGuid(),
            TransactionId = transaction.Id,
            Number = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            IssuedAtUtc = DateTime.UtcNow
        };

        await _repository.AddTransactionAndInvoiceAsync(transaction, invoice, cancellationToken);

        // Publish event to Saga instead of direct HTTP call
        await _publishEndpoint.Publish<IPaymentCompleted>(new
        {
            ShipmentId = request.ShipmentId,
            TransactionId = transaction.Id,
            Amount = request.Amount
        }, cancellationToken);

        return new PaymentResult
        {
            TransactionId = transaction.Id,
            Status = transaction.Status,
            InvoiceNumber = invoice.Number,
            Message = "Payment completed and shipment booked."
        };
    }

    public async Task<decimal> GetRevenueAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetTotalRevenueAsync(cancellationToken);
    }
}
