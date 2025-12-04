using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Backend.Config;
using Backend.Models.Enums;
using Backend.Repository.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Services;

public class JwtService(IOptions<JwtConfig> jwtConfig, ILogger<JwtService> logger) : IJwtService
{
    private readonly JwtConfig _jwtConfig = jwtConfig.Value;

    public string GenerateToken(Admin admin)
    {
        var jti = Guid.NewGuid().ToString("N"); // 生成唯一的JWT ID
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, admin.Uuid),
            new(JwtRegisteredClaimNames.Jti, jti),
            new(ClaimTypes.NameIdentifier, admin.Uuid),
            new(ClaimTypes.Name, admin.Username),
            new(ClaimTypes.Role, UserRole.Admin.ToString())
        };

        if (!string.IsNullOrEmpty(admin.Email))
        {
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, admin.Email));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Key));
        
        // 为密钥设置KeyId，解决kid缺失问题
        key.KeyId = Convert.ToBase64String(Encoding.UTF8.GetBytes(_jwtConfig.KeyId));
        
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 管理员使用专用的过期时间（12小时）
        var expires = DateTimeOffset.UtcNow.AddMinutes(_jwtConfig.AdminAccessTokenExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: claims,
            expires: expires.UtcDateTime,
            signingCredentials: creds
        );

        logger.LogDebug("为管理员生成JWT，jti: {Jti}，管理员ID: {AdminId}", jti, admin.Id);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Key));
        key.KeyId = Convert.ToBase64String(Encoding.UTF8.GetBytes(_jwtConfig.KeyId));
        
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = false // 不验证过期时间
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
        
        if (securityToken is not JwtSecurityToken jwtSecurityToken || 
            !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("无效的令牌");
        }

        return principal;
    }

    public string? GetAdminIdFromToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            return jsonToken.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "从令牌中提取管理员ID失败");
            return null;
        }
    }

    public DateTimeOffset? GetTokenExpiration(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jsonToken = tokenHandler.ReadJwtToken(token);
            return jsonToken.ValidTo;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "从令牌中提取过期时间失败");
            return null;
        }
    }

    public string GenerateUserToken(string userUuid, string username)
    {
        var jti = Guid.NewGuid().ToString("N");
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userUuid),
            new(JwtRegisteredClaimNames.Jti, jti),
            new(ClaimTypes.NameIdentifier, userUuid),
            new(ClaimTypes.Name, username),
            new(ClaimTypes.Role, UserRole.User.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Key));
        key.KeyId = Convert.ToBase64String(Encoding.UTF8.GetBytes(_jwtConfig.KeyId));
        
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTimeOffset.UtcNow.AddMinutes(_jwtConfig.AccessTokenExpiryMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: claims,
            expires: expires.UtcDateTime,
            signingCredentials: creds
        );

        logger.LogDebug("为用户生成JWT，jti: {Jti}，用户UUID: {UserUuid}", jti, userUuid);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public bool ValidateRefreshToken(string refreshToken)
    {
        // 简单验证：检查是否为有效的Base64字符串
        if (string.IsNullOrWhiteSpace(refreshToken))
            return false;

        try
        {
            Convert.FromBase64String(refreshToken);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
