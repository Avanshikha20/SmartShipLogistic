using AdminService.Application.DTOs;

namespace AdminService.Application.Interfaces;

public interface IDriverService
{
    Task<List<DriverDto>> GetAllDriversAsync(CancellationToken cancellationToken = default);
    Task<DriverDto> GetDriverByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DriverDto> CreateDriverAsync(DriverDto driverDto, CancellationToken cancellationToken = default);
    Task<DriverDto> UpdateDriverAsync(Guid id, DriverDto driverDto, CancellationToken cancellationToken = default);
    Task DeleteDriverAsync(Guid id, CancellationToken cancellationToken = default);
    
    // Driver Assignment Methods
    Task<DriverAssignmentDto> AssignDriverToShipmentAsync(AssignDriverRequest request, CancellationToken cancellationToken = default);
    Task<ShipmentDriverResponseDto> GetShipmentDriverAsync(Guid shipmentId, CancellationToken cancellationToken = default);
    Task UnassignDriverFromShipmentAsync(Guid shipmentId, CancellationToken cancellationToken = default);
}
