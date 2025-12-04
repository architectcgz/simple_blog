namespace Backend.Models.DTOs.User.Requests;

/// <summary>
/// 用户登录请求
/// </summary>
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
