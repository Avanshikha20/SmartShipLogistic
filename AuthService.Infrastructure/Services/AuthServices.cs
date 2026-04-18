using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Infrastructure.Services
{
    public class AuthServices : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthServices(AppDbContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }

        // ---------------- REGISTER ----------------
        public async Task<object> Register(RegisterRequestDto request)
        {
            // Check if user already exists
            var existing = _context.Users.FirstOrDefault(x => x.Email == request.Email);
            if (existing != null)
                return "Email already registered. Please login.";

            var user = new User
            {
                Name         = request.Name,
                Email        = request.Email,
                PasswordHash = request.Password,
                Role         = "CUSTOMER"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Send OTP for 2FA verification
            await GenerateAndSendOtpAsync(user);

            return new
            {
                Message = $"Registration successful! An OTP has been sent to {user.Email}. Please verify to activate your account.",
                Email   = user.Email
            };
        }

        // ---------------- LOGIN ----------------
        public async Task<object> Login(LoginRequestDto request)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == request.Email && x.PasswordHash == request.Password);

            if (user == null)
                return "Invalid credentials. Please check your email and password.";

            // If Admin, bypass OTP and give accessToken directly
            if (string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                var accessToken  = GenerateJwtToken(user);
                var refreshToken = GenerateRefreshToken();

                user.RefreshToken           = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

                await _context.SaveChangesAsync();

                return new
                {
                    Message      = "Login successful!",
                    Token        = accessToken,
                    RefreshToken = refreshToken,
                    User = new
                    {
                        user.Name,
                        user.Email
                    }
                };
            }

            // Otherwise, send OTP for 2FA verification (e.g. for CUSTOMERS)
            await GenerateAndSendOtpAsync(user);

            return new
            {
                Message = $"OTP sent to {user.Email}. Please verify to complete login.",
                Email   = user.Email
            };
        }

        // ---------------- VERIFY OTP ----------------
        public async Task<object> VerifyOtp(VerifyOtpRequestDto request)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == request.Email);

            if (user == null)
                return "User not found.";

            if (user.OtpCode == null || user.OtpExpiry == null)
                return "No OTP was requested. Please login or register first.";

            if (DateTime.UtcNow > user.OtpExpiry)
            {
                // Clear expired OTP
                user.OtpCode   = null;
                user.OtpExpiry = null;
                await _context.SaveChangesAsync();
                return "OTP has expired. Please login again to receive a new OTP.";
            }

            if (user.OtpCode != request.Otp.Trim())
                return "Invalid OTP. Please check and try again.";

            // OTP is valid — clear it and issue tokens
            user.OtpCode   = null;
            user.OtpExpiry = null;

            var accessToken  = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken           = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);

            await _context.SaveChangesAsync();

            return new
            {
                Message      = "Login successful!",
                Token        = accessToken,
                RefreshToken = refreshToken,
                User = new
                {
                    user.Name,
                    user.Email
                }
            };
        }

        // ---------------- REFRESH ----------------
        public async Task<object> Refresh(RefreshRequestDto request)
        {
            var user = _context.Users.FirstOrDefault(x => x.RefreshToken == request.RefreshToken);

            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return "Invalid or expired refresh token.";

            var newToken = GenerateJwtToken(user);

            return new { Token = newToken };
        }

        // ---------------- REVOKE ----------------
        public async Task<string> Revoke(string email)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
                return "User not found.";

            user.RefreshToken = null;
            await _context.SaveChangesAsync();

            return "Logged out successfully.";
        }

        // ================================================
        // PRIVATE HELPERS
        // ================================================

        /// <summary>Generates a 6-digit OTP, saves it to the user row, and emails it.</summary>
        private async Task GenerateAndSendOtpAsync(User user)
        {
            var otp = new Random().Next(100000, 999999).ToString();

            user.OtpCode   = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);
            await _context.SaveChangesAsync();

            var subject = "SmartShip Logistics — Your Verification OTP";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 480px; margin: auto; 
                            border: 1px solid #e0e0e0; border-radius: 10px; overflow: hidden;'>
                    <div style='background: linear-gradient(135deg, #1a73e8, #12b8a0); padding: 28px; text-align: center;'>
                        <h2 style='color: white; margin: 0; font-size: 22px;'> SmartShip Logistics</h2>
                        <p style='color: rgba(255,255,255,0.85); margin: 6px 0 0;'>Two-Factor Authentication</p>
                    </div>
                    <div style='padding: 32px 28px;'>
                        <p style='color: #333; font-size: 15px;'>Hello <strong>{user.Name}</strong>,</p>
                        <p style='color: #555; font-size: 14px; line-height: 1.6;'>
                            Use the OTP below to verify your identity. It is valid for <strong>5 minutes</strong>.
                        </p>
                        <div style='background: #f4f7fe; border-radius: 8px; text-align: center; padding: 22px; margin: 24px 0;'>
                            <span style='font-size: 38px; font-weight: 700; letter-spacing: 10px; color: #1a73e8;'>{otp}</span>
                        </div>
                        <p style='color: #888; font-size: 12px;'>
                            If you did not attempt to log in, please ignore this email. 
                            Never share this OTP with anyone.
                        </p>
                    </div>
                    <div style='background: #f9f9f9; padding: 14px 28px; text-align: center;'>
                        <p style='color: #aaa; font-size: 11px; margin: 0;'>© 2025 SmartShip Logistics. All rights reserved.</p>
                    </div>
                </div>";

            await _emailService.SendEmailAsync(user.Email, subject, body);
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,           user.Email),
                new Claim(ClaimTypes.Role,           user.Role),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var key         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims:            claims,
                expires:           DateTime.UtcNow.AddMinutes(15),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken() => Guid.NewGuid().ToString();
    }
}
