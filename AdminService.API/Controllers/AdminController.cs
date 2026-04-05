using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AdminService.Application.Interfaces;

namespace AdminService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // ---------------- DASHBOARD ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            return Ok(await _adminService.GetDashboard());
        }

        // ---------------- GET ALL SHIPMENTS ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpGet("shipments")]
        public IActionResult GetAllShipments()
        {
            // For now dummy data (can integrate later)
            return Ok(new { message = "All shipments (admin view)" });
        }

        // ---------------- RESOLVE ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpPut("shipments/{id}/resolve")]
        public async Task<IActionResult> Resolve(int id)
        {
            return Ok(await _adminService.ResolveShipment(id));
        }

        // ---------------- REPORTS ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpGet("reports")]
        public IActionResult Reports()
        {
            return Ok(new
            {
                TotalShipments = 100,
                Delivered = 60,
                Pending = 40
            });
        }
    }
}