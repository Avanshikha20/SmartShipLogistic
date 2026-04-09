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
    }
}