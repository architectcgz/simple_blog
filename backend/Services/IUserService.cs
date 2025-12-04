using Backend.Models.DTOs.User.Requests;
using Backend.Models.DTOs.User.Responses;

namespace Backend.Services;

public interface IUserService
{
    Task<LoginResponse> RegisterAsync(RegisterRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<UserResponse?> GetUserByUuidAsync(string uuid);
    Task<UserResponse?> GetUserByUsernameAsync(string username);
    Task UpdateUserAsync(string uuid, UpdateUserRequest request);
}
