namespace AuthService.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; }

        // REFRESH TOKEN FIELDS
        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }

        // OTP 2FA FIELDS
        public string? OtpCode { get; set; }

        public DateTime? OtpExpiry { get; set; }
    }
}