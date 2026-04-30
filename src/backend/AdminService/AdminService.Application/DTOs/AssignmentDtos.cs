namespace AdminService.Application.DTOs;

public sealed record AssignDriverRequest(
    Guid ShipmentId,
    Guid DriverId);

public sealed record DriverAssignmentDto(
    Guid Id,
    Guid ShipmentId,
    Guid DriverId,
    DateTime AssignedAtUtc,
    string Status);

public sealed record ShipmentDriverResponseDto(
    Guid ShipmentId,
    Guid DriverId,
    string DriverName,
    string PhoneNumber,
    string VehicleNumber,
    string VehicleType,
    string Status,
    DateTime AssignedAtUtc);
