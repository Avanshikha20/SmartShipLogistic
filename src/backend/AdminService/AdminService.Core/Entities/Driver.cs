namespace AdminService.Core.Entities;

public sealed class Driver
{
    public Guid DriverId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VehicleNumber { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string Status { get; set; } = "Available"; // Available / Busy / Offline
}
