using Backend.Models.DTOs.Auth.Requests;
using Backend.Models.DTOs.Auth.Responses;

namespace Backend.Services;

public interface IAuthService
{
    Task<AdminResponse?> Login(AdminLoginRequest loginDto);
    Task<TokenResponse> RefreshToken(RefreshTokenRequest request);
}