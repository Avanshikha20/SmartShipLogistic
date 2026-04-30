using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ChatAssistantService.API.Models;
using ChatAssistantService.API.Services;

namespace ChatAssistantService.API.Controllers;

[ApiController]
[Route("chat")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IChatAssistantService _chatService;

    public ChatController(IChatAssistantService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost("message")]
    public async Task<IActionResult> SendMessage([FromBody] ChatMessageRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var response = await _chatService.ProcessMessageAsync(userId, request.Message, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to process message", details = ex.Message });
        }
    }

    [HttpGet("shipments")]
    public async Task<IActionResult> GetUserShipments(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            var shipments = await _chatService.GetUserShipmentsAsync(userId, cancellationToken);
            return Ok(shipments);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to fetch shipments", details = ex.Message });
        }
    }
}
