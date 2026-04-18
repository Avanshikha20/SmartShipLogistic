using AuthService.Application.DTOs;

namespace AuthService.Application.Interfaces
{
    public interface IAuthService
    {
        Task<object> Register(RegisterRequestDto request);
        Task<object> Login(LoginRequestDto request);
        Task<object> Refresh(RefreshRequestDto request);
        Task<string> Revoke(string email);
        Task<object> VerifyOtp(VerifyOtpRequestDto request);
    }
}