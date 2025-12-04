namespace Backend.Repository.Entities;

/// <summary>
/// RefreshToken 实体 - 仅用于普通用户
/// 管理员使用固定过期策略，不使用 RefreshToken
/// Token 本身作为主键
/// </summary>
public class RefreshToken
{
    /// <summary>
    /// RefreshToken 字符串（主键）
    /// </summary>
    public string Token { get; set; } = string.Empty;
    
    /// <summary>
    /// 用户UUID
    /// </summary>
    public string UserUuid { get; set; } = string.Empty;
    
    /// <summary>
    /// 关联的用户
    /// </summary>
    public User User { get; set; } = null!;
    
    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// 是否已撤销
    /// </summary>
    public bool IsRevoked { get; set; }
}
