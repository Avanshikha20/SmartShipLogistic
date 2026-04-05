using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TrackingService.Application.Interfaces;

namespace TrackingService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingController : ControllerBase
    {
        private readonly ITrackingService _trackingService;

        public TrackingController(ITrackingService trackingService)
        {
            _trackingService = trackingService;
        }

        // ---------------- GET TRACKING ----------------
        [Authorize]
        [HttpGet("{shipmentId}")]
        public async Task<IActionResult> GetTracking(int shipmentId)
        {
            return Ok(await _trackingService.GetTracking(shipmentId));
        }

        // ---------------- ADD TRACKING ----------------
        [Authorize]
        [HttpPost("update")]
        public async Task<IActionResult> AddTracking(int shipmentId, string status)
        {
            return Ok(await _trackingService.AddTrackingEvent(shipmentId, status));
        }

        // ---------------- UPLOAD DOCUMENT ----------------
        [Authorize]
        [HttpPost("document")]
        public async Task<IActionResult> UploadDocument(int shipmentId, string fileName)
        {
            return Ok(await _trackingService.UploadDocument(shipmentId, fileName));
        }

        // ---------------- DELIVERY PROOF ----------------
        [Authorize]
        [HttpGet("{shipmentId}/delivery-proof")]
        public async Task<IActionResult> GetDeliveryProof(int shipmentId)
        {
            return Ok(await _trackingService.GetDeliveryProof(shipmentId));
        }
    }
}