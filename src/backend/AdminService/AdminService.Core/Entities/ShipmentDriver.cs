namespace AdminService.Core.Entities;

public sealed class ShipmentDriver
{
    public Guid Id { get; set; }
    public Guid ShipmentId { get; set; }
    public Guid DriverId { get; set; }
    public Driver? Driver { get; set; }
    public DateTime AssignedAtUtc { get; set; }
    public string Status { get; set; } = "Active"; // Active / Cancelled
}
