namespace Backend.Models.DTOs.User.Requests;

/// <summary>
/// 用户注册请求
/// </summary>
public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? NickName { get; set; }
}
