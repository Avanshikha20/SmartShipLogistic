using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Services;
using Shared.Models;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IPaymentApplicationService _paymentService;

    public PaymentController(IPaymentApplicationService paymentService)
    {
        _paymentService = paymentService;
    }

    private string GetToken()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        return authHeader.Replace("Bearer ", string.Empty);
    }

    [HttpPost("process")]
    public async Task<IActionResult> Process([FromBody] ProcessPaymentRequest request, CancellationToken cancellationToken)
    {
        var result = await _paymentService.ProcessPaymentAsync(request, GetToken(), cancellationToken);
        return Ok(result);
    }

    [HttpPost("create-order")]
    public async Task<IActionResult> CreateOrder([FromBody] RazorpayOrderRequest request, CancellationToken cancellationToken)
    {
        var orderId = await _paymentService.CreateRazorpayOrderAsync(request.ShipmentId, request.Amount, cancellationToken);
        return Ok(new { orderId });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] RazorpayVerifyRequest request, CancellationToken cancellationToken)
    {
        var result = await _paymentService.VerifyRazorpayPaymentAsync(
            request.ShipmentId, 
            request.Amount, 
            request.RazorpayOrderId, 
            request.RazorpayPaymentId, 
            request.RazorpaySignature, 
            GetToken(), 
            cancellationToken);
            
        return Ok(result);
    }

    public record RazorpayOrderRequest(Guid ShipmentId, decimal Amount);
    public record RazorpayVerifyRequest(Guid ShipmentId, decimal Amount, string RazorpayOrderId, string RazorpayPaymentId, string RazorpaySignature);

    [HttpGet("metrics/revenue")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetRevenue(CancellationToken cancellationToken)
    {
        var total = await _paymentService.GetRevenueAsync(cancellationToken);
        return Ok(new { TotalRevenue = total });
    }
}
