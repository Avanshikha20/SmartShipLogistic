using AdminService.Application.DTOs;
using AdminService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class DriverController : ControllerBase
{
    private readonly IDriverService _driverService;

    public DriverController(IDriverService driverService)
    {
        _driverService = driverService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DriverDto>>> GetAllDrivers(CancellationToken cancellationToken)
    {
        var drivers = await _driverService.GetAllDriversAsync(cancellationToken);
        return Ok(drivers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DriverDto>> GetDriverById(Guid id, CancellationToken cancellationToken)
    {
        var driver = await _driverService.GetDriverByIdAsync(id, cancellationToken);
        return Ok(driver);
    }

    [HttpPost]
    public async Task<ActionResult<DriverDto>> CreateDriver([FromBody] DriverDto driverDto, CancellationToken cancellationToken)
    {
        var createdDriver = await _driverService.CreateDriverAsync(driverDto, cancellationToken);
        return CreatedAtAction(nameof(GetDriverById), new { id = createdDriver.DriverId }, createdDriver);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DriverDto>> UpdateDriver(Guid id, [FromBody] DriverDto driverDto, CancellationToken cancellationToken)
    {
        var updatedDriver = await _driverService.UpdateDriverAsync(id, driverDto, cancellationToken);
        return Ok(updatedDriver);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDriver(Guid id, CancellationToken cancellationToken)
    {
        await _driverService.DeleteDriverAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Assign a driver to a shipment (Admin only)
    /// </summary>
    /// <remarks>
    /// This endpoint allows admins to manually assign a driver to a shipment.
    /// The assigned driver's status is updated to "Busy" and the customer is notified
    /// with the driver's name and contact details.
    /// 
    /// Example request:
    /// POST /api/driver/assign
    /// {
    ///   "shipmentId": "550e8400-e29b-41d4-a716-446655440000",
    ///   "driverId": "650e8400-e29b-41d4-a716-446655440001"
    /// }
    /// </remarks>
    [HttpPost("assign")]
    public async Task<ActionResult<DriverAssignmentDto>> AssignDriverToShipment(
        [FromBody] AssignDriverRequest request,
        CancellationToken cancellationToken)
    {
        var assignment = await _driverService.AssignDriverToShipmentAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetShipmentDriver), new { shipmentId = assignment.ShipmentId }, assignment);
    }

    /// <summary>
    /// Get the assigned driver for a shipment (Available for Customers and Admins)
    /// </summary>
    /// <remarks>
    /// Customers can view the driver assigned to their shipment along with contact details.
    /// Returns the driver's name, phone number, vehicle details, and assignment time.
    /// </remarks>
    [HttpGet("shipment/{shipmentId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ShipmentDriverResponseDto>> GetShipmentDriver(
        Guid shipmentId,
        CancellationToken cancellationToken)
    {
        var shipmentDriver = await _driverService.GetShipmentDriverAsync(shipmentId, cancellationToken);
        if (shipmentDriver == null)
            return NotFound();

        return Ok(shipmentDriver);
    }

    /// <summary>
    /// Unassign a driver from a shipment (Admin only)
    /// </summary>
    /// <remarks>
    /// This endpoint allows admins to unassign a driver from a shipment.
    /// The driver's status is updated back to "Available".
    /// </remarks>
    [HttpDelete("unassign/{shipmentId:guid}")]
    public async Task<IActionResult> UnassignDriverFromShipment(
        Guid shipmentId,
        CancellationToken cancellationToken)
    {
        await _driverService.UnassignDriverFromShipmentAsync(shipmentId, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Internal endpoint — called by ShipmentService when a shipment is marked Delivered.
    /// Not exposed through the API Gateway. Silently succeeds if no driver is assigned.
    /// </summary>
    [HttpDelete("internal/unassign-on-delivery/{shipmentId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> UnassignOnDelivery(
        Guid shipmentId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _driverService.UnassignDriverFromShipmentAsync(shipmentId, cancellationToken);
        }
        catch (Exception)
        {
            // No driver was assigned — nothing to do, still return 200
        }
        return Ok();
    }
}
