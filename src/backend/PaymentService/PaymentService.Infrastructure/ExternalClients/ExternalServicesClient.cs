using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using PaymentService.Application.Interfaces;

namespace PaymentService.Infrastructure.ExternalClients;

public class ExternalServicesClient : IExternalServicesClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _shipmentServiceUrl;

    public ExternalServicesClient(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _shipmentServiceUrl = config["Services:Shipment"] ?? "http://localhost:5002";
    }

    public async Task<bool> UpdateShipmentStatusAsync(Guid shipmentId, string status, string token, CancellationToken cancellationToken = default)
    {
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var statusResponse = await client.PutAsJsonAsync(
            $"{_shipmentServiceUrl}/shipments/{shipmentId}/status",
            new { Status = status },
            cancellationToken);

        return statusResponse.IsSuccessStatusCode;
    }
}
