using System.Security.Claims;
using Backend.Repository.Entities;

namespace Backend.Services;

public interface IJwtService
{
    /// <summary>
    /// 生成JWT访问令牌
    /// </summary>
    string GenerateToken(Admin admin);
    
    /// <summary>
    /// 从过期的token中获取ClaimsPrincipal（用于刷新token）
    /// </summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    
    /// <summary>
    /// 从JWT token中提取管理员ID
    /// </summary>
    string? GetAdminIdFromToken(string token);
    
    /// <summary>
    /// 获取JWT token的过期时间
    /// </summary>
    DateTimeOffset? GetTokenExpiration(string token);
    
    /// <summary>
    /// 生成用户JWT访问令牌
    /// </summary>
    string GenerateUserToken(string userId, string username);
    
    /// <summary>
    /// 生成Refresh Token
    /// </summary>
    string GenerateRefreshToken();
    
    /// <summary>
    /// 验证Refresh Token是否有效
    /// </summary>
    bool ValidateRefreshToken(string refreshToken);
}
