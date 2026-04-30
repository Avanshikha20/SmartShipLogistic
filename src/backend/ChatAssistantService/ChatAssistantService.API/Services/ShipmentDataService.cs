using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Shared.Models;

namespace ChatAssistantService.API.Services;

public class ShipmentDataService : IShipmentDataService
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ShipmentDataService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ShipmentDataService(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ShipmentDataService> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<List<ShipmentDto>> GetUserShipmentsAsync(string userId, CancellationToken cancellationToken)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"/shipments/user/{userId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch shipments for user {UserId}: {StatusCode}", userId, response.StatusCode);
                return new List<ShipmentDto>();
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<List<ShipmentDto>>(json, JsonOptions) ?? new List<ShipmentDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching shipments for user {UserId}", userId);
            return new List<ShipmentDto>();
        }
    }

    public async Task<ShipmentDto?> GetShipmentByIdAsync(Guid shipmentId, CancellationToken cancellationToken)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.GetAsync($"/shipments/{shipmentId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch shipment {ShipmentId}: {StatusCode}", shipmentId, response.StatusCode);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            return JsonSerializer.Deserialize<ShipmentDto>(json, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching shipment {ShipmentId}", shipmentId);
            return null;
        }
    }

    private void SetAuthHeader()
    {
        var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"]
            .ToString()
            .Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(token))
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
