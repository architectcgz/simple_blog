using Backend.Models.DTOs.Article.Requests;
using Backend.Models.DTOs.Article.Responses;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/articles")]
public class AdminArticlesController(IArticleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ArticleListResponse>> GetAllArticles(
        [FromQuery] string? status,
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await service.GetAllArticles(status, category, search, page, pageSize);

        return Ok(result);
    }

    [HttpGet("{uuid}")]
    public async Task<ActionResult<ArticleResponse>> GetArticle(string uuid)
    {
        var article = await service.GetArticleByUuid(uuid);

        if (article == null)
        {
            return NotFound();
        }

        return Ok(article);
    }

    [HttpPut("{uuid}/approve")]
    public async Task<IActionResult> ApproveArticle(string uuid, [FromBody] ApproveArticleRequest request)
    {
        try
        {
            await service.ApproveArticle(uuid, request);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{uuid}/reject")]
    public async Task<IActionResult> RejectArticle(string uuid)
    {
        try
        {
            await service.RejectArticle(uuid);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{uuid}")]
    public async Task<IActionResult> DeleteArticle(string uuid)
    {
        try
        {
            await service.DeleteArticle(uuid);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}