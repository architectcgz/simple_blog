using Backend.Models.DTOs.Article.Requests;
using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Common;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController(IArticleService service,ILogger<ArticlesController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ArticleResponse>>> GetArticles(
        [FromQuery] string? categoryUuid,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await service.GetApprovedArticles(categoryUuid, page, pageSize);

        return Ok(result);
    }

    [HttpGet("{uuid}")]
    public async Task<ActionResult<ArticleResponse>> GetArticle(string uuid)
    {
        var article = await service.GetApprovedArticleByUuid(uuid);

        if (article == null)
        {
            return NotFound();
        }

        return Ok(article);
    }

    [Authorize(Roles = "User")]
    [HttpPost]
    public async Task<ActionResult<ArticleResponse>> CreateArticle(CreateArticleRequest createArticleDto)
    {
        var userUuid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        logger.LogInformation("User UUID: {UserUuid}", userUuid);
        if (string.IsNullOrEmpty(userUuid))
        {
            return Unauthorized(new { message = "无效的认证信息" });
        }

        createArticleDto.UserUuid = userUuid;

        var articleDto = await service.CreateArticle(createArticleDto);
        return CreatedAtAction(nameof(GetArticle), new { uuid = articleDto.Uuid }, articleDto);
    }

    [HttpPost("{uuid}/view")]
    public async Task<IActionResult> IncrementViewCount(string uuid)
    {
        // 获取客户端IP地址
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        
        // 如果通过代理，尝试从X-Forwarded-For获取真实IP
        if (HttpContext.Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();
        }
        
        // 获取用户UUID（如果已登录）
        var userUuid = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        var success = await service.IncrementViewCount(uuid, ipAddress, userUuid);
        
        if (!success)
        {
            return NotFound(new { message = "文章不存在或未发布" });
        }

        return NoContent();
    }
}