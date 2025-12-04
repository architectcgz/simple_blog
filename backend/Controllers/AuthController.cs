using Backend.Models.DTOs.Auth.Requests;
using Backend.Models.DTOs.Auth.Responses;
using Backend.Repository;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Backend.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtService _jwtService;
    private readonly BlogDbContext _context;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService, 
        IJwtService jwtService, 
        BlogDbContext context,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _jwtService = jwtService;
        _context = context;
        _logger = logger;
    }

    [HttpPost("auth/admin/login")]
    public async Task<ActionResult<AdminResponse>> Login([FromBody] AdminLoginRequest loginDto)
    {
        var adminDto = await _authService.Login(loginDto);
        if (adminDto == null)
        {
            return Unauthorized(new { message = "用户名或密码错误" });
        }
        
        return Ok(adminDto);
    }

    [Authorize]
    [HttpGet("admin/me")]
    public async Task<ActionResult<AdminResponse>> GetCurrentAdmin()
    {
        var adminUuidClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminUuidClaim))
        {
            _logger.LogWarning("令牌中的管理员UUID无效");
            return Unauthorized(new { message = "无效的认证信息" });
        }

        var admin = await _context.Admins
            .Where(a => a.Uuid == adminUuidClaim)
            .Select(a => new
            {
                a.Id,
                a.Username,
                a.Email
            })
            .FirstOrDefaultAsync();
            
        if (admin == null)
        {
            _logger.LogWarning("未找到管理员: {AdminUuid}", adminUuidClaim);
            return NotFound(new { message = "管理员不存在" });
        }

        return Ok(admin);
    }
    
    [Authorize]
    [HttpPost("auth/admin/logout")]
    public IActionResult Logout()
    {
        // 客户端删除token即可
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        _logger.LogInformation("管理员 {Username} 登出成功", username);
        return Ok(new { message = "登出成功" });
    }

    [HttpPost("auth/refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var result = await _authService.RefreshToken(request);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("令牌刷新失败: {Message}", ex.Message);
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新令牌时发生错误");
            return StatusCode(500, new { message = "刷新token时发生错误" });
        }
    }
}