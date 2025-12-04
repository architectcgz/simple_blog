namespace Backend.Models.DTOs.Auth.Requests;

/// <summary>
/// 管理员登录请求
/// </summary>
public class AdminLoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
