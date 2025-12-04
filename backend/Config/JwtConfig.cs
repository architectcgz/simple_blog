namespace Backend.Config;

/// <summary>
/// JWT 认证配置
/// </summary>
public class JwtConfig
{
    /// <summary>
    /// JWT 密钥
    /// </summary>
    public string Key { get; set; } = string.Empty;
    
    /// <summary>
    /// JWT 签发者
    /// </summary>
    public string Issuer { get; set; } = string.Empty;
    
    /// <summary>
    /// JWT 受众
    /// </summary>
    public string Audience { get; set; } = string.Empty;
    
    /// <summary>
    /// 普通用户 Access Token 有效期（分钟）
    /// 默认60分钟（1小时）
    /// </summary>
    public int AccessTokenExpiryMinutes { get; set; } = 60;
    
    /// <summary>
    /// 管理员 Access Token 有效期（分钟）
    /// 默认720分钟（12小时）
    /// </summary>
    public int AdminAccessTokenExpiryMinutes { get; set; } = 720;
    
    /// <summary>
    /// Refresh Token 有效期（分钟）
    /// 默认10080分钟（7天）
    /// </summary>
    public int RefreshTokenExpiryMinutes { get; set; } = 10080;
    
    /// <summary>
    /// JWT KeyId（用于解决kid缺失问题）
    /// </summary>
    public string KeyId { get; set; } = "simple-blog-jwt-key";
}
