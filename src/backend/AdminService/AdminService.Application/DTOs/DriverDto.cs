namespace AdminService.Application.DTOs;

public sealed record DriverDto(
    Guid DriverId,
    string Name,
    string PhoneNumber,
    string VehicleNumber,
    string VehicleType,
    string Status);
