using Microsoft.Extensions.Configuration;
using PaymentService.Application.Interfaces;
using Razorpay.Api;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PaymentService.Infrastructure.ExternalClients;

public class RazorpayService : IRazorpayService
{
    private readonly string _keyId;
    private readonly string _keySecret;

    public RazorpayService(IConfiguration configuration)
    {
        _keyId = configuration["Razorpay:KeyId"] ?? throw new ArgumentNullException("Razorpay:KeyId is missing");
        _keySecret = configuration["Razorpay:KeySecret"] ?? throw new ArgumentNullException("Razorpay:KeySecret is missing");
    }

    public async Task<string> CreateOrderAsync(decimal amount, string currency = "INR", string receipt = "")
    {
        RazorpayClient client = new RazorpayClient(_keyId, _keySecret);

        Dictionary<string, object> options = new Dictionary<string, object>();
        options.Add("amount", (int)(amount * 100)); // amount in the smallest currency unit (paise for INR)
        options.Add("receipt", receipt);
        options.Add("currency", currency);
        options.Add("payment_capture", "1"); // 1 for auto-capture, 0 for manual capture

        Order order = client.Order.Create(options);
        return order["id"].ToString();
    }

    public bool VerifySignature(string orderId, string paymentId, string signature)
    {
        try
        {
            Dictionary<string, string> attributes = new Dictionary<string, string>();
            attributes.Add("razorpay_payment_id", paymentId);
            attributes.Add("razorpay_order_id", orderId);
            attributes.Add("razorpay_signature", signature);

            Utils.verifyPaymentSignature(attributes);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
