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
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
            return Ok(await _adminService.GetDashboard(token));
        }

        // ---------------- GET ALL SHIPMENTS ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpGet("shipments")]
        public async Task<IActionResult> GetAllShipments()
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
            // For now dummy data (can integrate later)
            //return Ok(new { message = "All shipments (admin view)" });
            return Ok(await _adminService.GetAll(token));
        }

        // ---------------- RESOLVE ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpPut("shipments/{id}/resolve")]
        public async Task<IActionResult> Resolve(int id)
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
            return Ok(await _adminService.ResolveShipment(id, token));
        }

        // ---------------- REPORTS ----------------
        [Authorize(Roles = "ADMIN")]
        [HttpGet("reports")]
        public async Task<IActionResult> Reports()
        {
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Replace("Bearer ", "");
            return Ok(await _adminService.GetReports(token));
        }
    }
}