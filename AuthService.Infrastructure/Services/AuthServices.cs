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

        public AuthServices(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // ---------------- REGISTER ----------------
        public async Task<string> Register(RegisterRequestDto request)
        {
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = request.Password,
                Role = "CUSTOMER"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "User Registered Successfully";
        }

        // ---------------- LOGIN ----------------
        public async Task<object> Login(LoginRequestDto request)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == request.Email && x.PasswordHash == request.Password);

            if (user == null)
                return "Invalid Credentials";

            var token = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);

            await _context.SaveChangesAsync();

            return new
            {
                Token = token,
                RefreshToken = refreshToken
            };
        }

        // ---------------- REFRESH ----------------
        public async Task<object> Refresh(RefreshRequestDto request)
        {
            var user = _context.Users.FirstOrDefault(x => x.RefreshToken == request.RefreshToken);

            if (user == null || user.RefreshTokenExpiryTime <= DateTime.Now)
                return "Invalid Refresh Token";

            var newToken = GenerateJwtToken(user);

            return new
            {
                Token = newToken
            };
        }

        // ---------------- REVOKE ----------------
        public async Task<string> Revoke(string email)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
                return "User not found";

            user.RefreshToken = null;
            await _context.SaveChangesAsync();

            return "Logged out successfully";
        }

        // ---------------- JWT ----------------
        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ---------------- REFRESH TOKEN ----------------
        private string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }
    }
}