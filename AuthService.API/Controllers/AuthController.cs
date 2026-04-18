using Microsoft.AspNetCore.Mvc;
using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;

namespace AuthService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            return Ok(await _authService.Register(request));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            return Ok(await _authService.Login(request));
        }

        /// <summary>
        /// Step 2 of 2FA — submit the OTP received by email to get your JWT + Refresh tokens.
        /// </summary>
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequestDto request)
        {
            return Ok(await _authService.VerifyOtp(request));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto request)
        {
            return Ok(await _authService.Refresh(request));
        }

        [HttpPost("revoke")]
        public async Task<IActionResult> Revoke(string email)
        {
            return Ok(await _authService.Revoke(email));
        }
    }
}