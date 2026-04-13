using System;
using System.Net.Http.Headers;
namespace AdminService.Infrastructure.Client;

public class ShipmentClient
{
    private readonly HttpClient _http;

    public ShipmentClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> GetAllShipments(string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/shipment");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));

        var response = await _http.SendAsync(request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }

    public async Task ResolveShipment(int id, string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, $"/api/shipment/{id}/status");
        
        request.Content = new StringContent("\"Resolved\"", System.Text.Encoding.UTF8, "application/json");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Replace("Bearer ", ""));

        var response = await _http.SendAsync(request);

        response.EnsureSuccessStatusCode();
    }
}
