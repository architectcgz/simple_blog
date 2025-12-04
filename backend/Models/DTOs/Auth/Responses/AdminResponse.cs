namespace Backend.Models.DTOs.Auth.Responses;

/// <summary>
/// 管理员响应（包含Token）
/// 管理员Token固定12小时过期，不支持自动刷新
/// </summary>
public class AdminResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Token { get; set; } = string.Empty;
}
