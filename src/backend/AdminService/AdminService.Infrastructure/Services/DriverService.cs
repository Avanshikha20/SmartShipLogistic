using AdminService.Application.DTOs;
using AdminService.Application.Interfaces;
using AdminService.Core.Entities;
using AdminService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Exceptions;

namespace AdminService.Infrastructure.Services;

public class DriverService : IDriverService
{
    private readonly AdminDbContext _context;
    private readonly IExternalServicesClient _externalClient;

    public DriverService(AdminDbContext context, IExternalServicesClient externalClient)
    {
        _context = context;
        _externalClient = externalClient;
    }

    public async Task<List<DriverDto>> GetAllDriversAsync(CancellationToken cancellationToken = default)
    {
        var drivers = await _context.Drivers.ToListAsync(cancellationToken);
        return drivers.Select(ToDto).ToList();
    }

    public async Task<DriverDto> GetDriverByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var driver = await _context.Drivers.FindAsync(new object[] { id }, cancellationToken);
        if (driver == null)
            throw new NotFoundException($"Driver with ID {id} not found.");

        return ToDto(driver);
    }

    public async Task<DriverDto> CreateDriverAsync(DriverDto driverDto, CancellationToken cancellationToken = default)
    {
        var driver = new Driver
        {
            DriverId = Guid.NewGuid(),
            Name = driverDto.Name,
            PhoneNumber = driverDto.PhoneNumber,
            VehicleNumber = driverDto.VehicleNumber,
            VehicleType = driverDto.VehicleType,
            Status = driverDto.Status
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync(cancellationToken);

        return ToDto(driver);
    }

    public async Task<DriverDto> UpdateDriverAsync(Guid id, DriverDto driverDto, CancellationToken cancellationToken = default)
    {
        var driver = await _context.Drivers.FindAsync(new object[] { id }, cancellationToken);
        if (driver == null)
            throw new NotFoundException($"Driver with ID {id} not found.");

        driver.Name = driverDto.Name;
        driver.PhoneNumber = driverDto.PhoneNumber;
        driver.VehicleNumber = driverDto.VehicleNumber;
        driver.VehicleType = driverDto.VehicleType;
        driver.Status = driverDto.Status;

        await _context.SaveChangesAsync(cancellationToken);

        return ToDto(driver);
    }

    public async Task DeleteDriverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var driver = await _context.Drivers.FindAsync(new object[] { id }, cancellationToken);
        if (driver == null)
            throw new NotFoundException($"Driver with ID {id} not found.");

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<DriverAssignmentDto> AssignDriverToShipmentAsync(AssignDriverRequest request, CancellationToken cancellationToken = default)
    {
        // Verify driver exists
        var driver = await _context.Drivers.FindAsync(new object[] { request.DriverId }, cancellationToken);
        if (driver == null)
            throw new NotFoundException($"Driver with ID {request.DriverId} not found.");

        // Check if a driver is already assigned to this shipment
        var existingAssignment = await _context.ShipmentDrivers
            .FirstOrDefaultAsync(sd => sd.ShipmentId == request.ShipmentId && sd.Status == "Active", cancellationToken);

        if (existingAssignment != null)
        {
            // Unassign the previous driver
            existingAssignment.Status = "Cancelled";
        }

        // Create new assignment
        var assignment = new ShipmentDriver
        {
            Id = Guid.NewGuid(),
            ShipmentId = request.ShipmentId,
            DriverId = request.DriverId,
            AssignedAtUtc = DateTime.UtcNow,
            Status = "Active"
        };

        _context.ShipmentDrivers.Add(assignment);
        await _context.SaveChangesAsync(cancellationToken);

        // Update driver status to Busy
        driver.Status = "Busy";
        await _context.SaveChangesAsync(cancellationToken);

        // Send notification to customer
        await SendDriverAssignmentNotificationAsync(request.ShipmentId, driver, cancellationToken);

        return new DriverAssignmentDto(
            assignment.Id,
            assignment.ShipmentId,
            assignment.DriverId,
            assignment.AssignedAtUtc,
            assignment.Status);
    }

    public async Task<ShipmentDriverResponseDto> GetShipmentDriverAsync(Guid shipmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await _context.ShipmentDrivers
            .Include(sd => sd.Driver)
            .FirstOrDefaultAsync(sd => sd.ShipmentId == shipmentId && sd.Status == "Active", cancellationToken);

        if (assignment?.Driver == null)
            return null;

        return new ShipmentDriverResponseDto(
            assignment.ShipmentId,
            assignment.DriverId,
            assignment.Driver.Name,
            assignment.Driver.PhoneNumber,
            assignment.Driver.VehicleNumber,
            assignment.Driver.VehicleType,
            assignment.Driver.Status,
            assignment.AssignedAtUtc);
    }

    public async Task UnassignDriverFromShipmentAsync(Guid shipmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await _context.ShipmentDrivers
            .FirstOrDefaultAsync(sd => sd.ShipmentId == shipmentId && sd.Status == "Active", cancellationToken);

        if (assignment == null)
            throw new NotFoundException($"No active driver assigned to shipment {shipmentId}.");

        // Mark assignment as cancelled
        assignment.Status = "Cancelled";

        // Update driver status to Available
        var driver = await _context.Drivers.FindAsync(new object[] { assignment.DriverId }, cancellationToken);
        if (driver != null)
        {
            driver.Status = "Available";
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SendDriverAssignmentNotificationAsync(Guid shipmentId, Driver driver, CancellationToken cancellationToken)
    {
        try
        {
            var message = $"Your delivery agent {driver.Name} is assigned. Contact: {driver.PhoneNumber}";
            var notificationRequest = new { ShipmentId = shipmentId, Message = message, Type = "DriverAssignment" };

            // Call notification service
            await _externalClient.SendShipmentNotificationAsync(notificationRequest, cancellationToken);
        }
        catch (Exception ex)
        {
            // Log the exception but don't fail the assignment due to notification failure
            System.Diagnostics.Debug.WriteLine($"Failed to send driver assignment notification: {ex.Message}");
        }
    }

    private static DriverDto ToDto(Driver driver) =>
        new(driver.DriverId, driver.Name, driver.PhoneNumber, driver.VehicleNumber, driver.VehicleType, driver.Status);
}
