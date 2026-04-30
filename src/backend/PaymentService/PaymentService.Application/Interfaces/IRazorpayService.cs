using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PaymentService.Application.Interfaces;

public interface IRazorpayService
{
    Task<string> CreateOrderAsync(decimal amount, string currency = "INR", string receipt = "");
    bool VerifySignature(string orderId, string paymentId, string signature);
}
