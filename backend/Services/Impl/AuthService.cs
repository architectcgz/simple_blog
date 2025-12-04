using Backend.Models.DTOs.Auth.Requests;
using Backend.Models.DTOs.Auth.Responses;
using Backend.Models.Enums;
using Backend.Repository;
using Backend.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Backend.Config;

namespace Backend.Services.Impl;

public class AuthService(
    BlogDbContext context, 
    IJwtService jwtService, 
    IOptions<JwtConfig> jwtConfig,
    ILogger<AuthService> logger)
    : IAuthService
{
    private readonly JwtConfig _jwtConfig = jwtConfig.Value;

    public async Task<AdminResponse?> Login(AdminLoginRequest loginDto)
    {
        // 使用 Email 作为登录凭证
        var admin = await context.Admins.FirstOrDefaultAsync(a => a.Email == loginDto.Username);
        if (admin == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, admin.PasswordHash))
        {
            logger.LogWarning("邮箱 {Email} 登录失败", loginDto.Username);
            return null;
        }

        // 管理员只生成 access token，不生成 refresh token（12小时固定过期）
        var token = jwtService.GenerateToken(admin);

        logger.LogInformation("管理员 {Email} ({Username}) 登录成功，Token将在12小时后过期", admin.Email, admin.Username);

        return new AdminResponse
        {
            Id = admin.Id,
            Username = admin.Username,
            Email = admin.Email,
            Token = token
            // 管理员不返回 RefreshToken，过期后需要重新登录
        };
    }

    public async Task<TokenResponse> RefreshToken(RefreshTokenRequest request)
    {
        // 从过期的token中获取用户信息
        var principal = jwtService.GetPrincipalFromExpiredToken(request.Token);
        if (principal == null)
        {
            logger.LogWarning("提供的令牌无效，无法刷新");
            throw new UnauthorizedAccessException("无效的令牌");
        }

        var userIdClaim = principal.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim))
        {
            logger.LogWarning("令牌中的用户ID无效");
            throw new UnauthorizedAccessException("无效的令牌");
        }

        // 验证refresh token（仅用于普通用户）
        var storedRefreshToken = await context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && rt.UserUuid == userIdClaim);

        if (storedRefreshToken == null)
        {
            logger.LogWarning("未找到用户 {UserUuid} 的刷新令牌", userIdClaim);
            throw new UnauthorizedAccessException("无效的刷新令牌");
        }

        if (storedRefreshToken.IsRevoked)
        {
            logger.LogWarning("用户 {UserUuid} 使用了已撤销的刷新令牌", userIdClaim);
            throw new UnauthorizedAccessException("刷新令牌已被撤销");
        }

        if (storedRefreshToken.ExpiresAt < DateTime.UtcNow)
        {
            logger.LogWarning("用户 {UserUuid} 使用了已过期的刷新令牌", userIdClaim);
            throw new UnauthorizedAccessException("刷新令牌已过期");
        }

        // 获取用户信息（使用Uuid）
        var user = await context.Users.FirstOrDefaultAsync(u => u.Uuid == userIdClaim);
        if (user == null)
        {
            logger.LogWarning("未找到用户: {UserUuid}", userIdClaim);
            throw new UnauthorizedAccessException("用户不存在");
        }

        // 生成新的token和refresh token
        var newToken = jwtService.GenerateUserToken(user.Uuid, user.Username);
        var newRefreshToken = jwtService.GenerateRefreshToken();
        var refreshTokenExpires = DateTime.UtcNow.AddMinutes(_jwtConfig.RefreshTokenExpiryMinutes);

        // 撤销旧的refresh token
        storedRefreshToken.IsRevoked = true;
        context.RefreshTokens.Update(storedRefreshToken);

        // 保存新的refresh token
        var newRefreshTokenEntity = new RefreshToken
        {
            Token = newRefreshToken,
            UserUuid = user.Uuid,
            ExpiresAt = refreshTokenExpires,
            CreatedAt = DateTime.UtcNow,
            IsRevoked = false
        };
        context.RefreshTokens.Add(newRefreshTokenEntity);

        await context.SaveChangesAsync();

        logger.LogInformation("用户 {UserUuid} 的令牌刷新成功", user.Uuid);

        return new TokenResponse
        {
            Token = newToken,
            RefreshToken = newRefreshToken,
            RefreshTokenExpires = refreshTokenExpires
        };
    }
}