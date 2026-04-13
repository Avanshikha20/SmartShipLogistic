using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ShipmentService.Application.DTOs;
using ShipmentService.Application.Interfaces;
using System.Security.Claims;

namespace ShipmentService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;

        public ShipmentController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        // ---------------- CREATE ----------------
        [Authorize(Roles = "CUSTOMER")]
        [HttpPost]
        public async Task<IActionResult> CreateShipment(CreateShipmentDto request)
        {
            var userEmail = User.FindFirst(ClaimTypes.Name)?.Value;

            var result = await _shipmentService.CreateShipment(request, userEmail);

            return Ok(result);
        }

        // ---------------- GET BY ID ----------------
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var shipment = await _shipmentService.GetShipmentById(id);

            if (shipment == null)
                return NotFound();

            var userEmail = User.FindFirst(ClaimTypes.Name)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            // Security Fix: Prevent IDOR. Customers can only view their own shipments
            if (userRole != "ADMIN" && shipment.UserEmail != userEmail)
            {
                return Forbid("You are not authorized to view this shipment.");
            }

            return Ok(shipment);
        }

        // ---------------- GET MY SHIPMENTS ----------------
        [Authorize(Roles = "CUSTOMER")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyShipments()
        {
            var userEmail = User.FindFirst(ClaimTypes.Name)?.Value;

            var shipments = await _shipmentService.GetMyShipments(userEmail);

            return Ok(shipments);
        }
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var shipments = await _shipmentService.GetAllShipments();
            return Ok(shipments);
        }

        // ---------------- UPDATE STATUS ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var updatedShipment = await _shipmentService.UpdateShipmentStatus(id, status);
                if (updatedShipment == null)
                    return NotFound($"Shipment with ID {id} not found.");

                return Ok(updatedShipment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}