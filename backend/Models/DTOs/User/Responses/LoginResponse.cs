namespace Backend.Models.DTOs.User.Responses;

/// <summary>
/// 用户登录响应
/// </summary>
public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserResponse User { get; set; } = null!;
}
