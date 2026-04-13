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
        [HttpGet("{trackingNumber}")]
        public async Task<IActionResult> GetTracking(string trackingNumber)
        {
            return Ok(await _trackingService.GetTracking(trackingNumber));
        }


        // ---------------- UPLOAD DOCUMENT ----------------
        [Authorize]
        [HttpPost("document")]
        public async Task<IActionResult> UploadDocument(string trackingNumber, string fileName)
        {
            return Ok(await _trackingService.UploadDocument(trackingNumber, fileName));
        }

        // ---------------- DELIVERY PROOF ----------------
        [Authorize]
        [HttpGet("{trackingNumber}/delivery-proof")]
        public async Task<IActionResult> GetDeliveryProof(string trackingNumber)
        {
            return Ok(await _trackingService.GetDeliveryProof(trackingNumber));
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPost("{trackingNumber}/delivery-proof")]
        public async Task<IActionResult> UploadDeliveryProof(string trackingNumber, string proofImagePath)
        {
            try
            {
                var result = await _trackingService.UploadDeliveryProof(trackingNumber, proofImagePath);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}