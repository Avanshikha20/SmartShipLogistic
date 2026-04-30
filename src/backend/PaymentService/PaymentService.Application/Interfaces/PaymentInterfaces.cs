using PaymentService.Core.Entities;

namespace PaymentService.Application.Interfaces;

public interface IPaymentRepository
{
    Task AddTransactionAndInvoiceAsync(Transaction transaction, Invoice invoice, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalRevenueAsync(CancellationToken cancellationToken = default);
}

public interface IExternalServicesClient
{
    Task<bool> UpdateShipmentStatusAsync(Guid shipmentId, string status, string token, CancellationToken cancellationToken = default);
}
