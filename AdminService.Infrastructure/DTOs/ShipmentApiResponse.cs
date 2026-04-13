namespace AdminService.Infrastructure.DTOs;

public class ShipmentApiResponse
{
    public List<ShipmentResponseDto> Data { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; }
}
