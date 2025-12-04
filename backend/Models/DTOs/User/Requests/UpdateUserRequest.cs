namespace Backend.Models.DTOs.User.Requests;

/// <summary>
/// 更新用户信息请求
/// </summary>
public class UpdateUserRequest
{
    public string? NickName { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
}
