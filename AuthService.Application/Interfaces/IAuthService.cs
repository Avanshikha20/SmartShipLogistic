using AuthService.Application.DTOs;

namespace AuthService.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(RegisterRequestDto request);
        Task<object> Login(LoginRequestDto request);
        Task<object> Refresh(RefreshRequestDto request);
        Task<string> Revoke(string email);
    }
}