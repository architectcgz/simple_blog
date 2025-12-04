using Backend.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin")]
public class AdminDashboardController(BlogDbContext context) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<object>> GetDashboardStats()
    {
        var totalArticles = await context.Articles.CountAsync();
        var pendingArticles = await context.Articles.CountAsync(a => a.Status == Backend.Enums.ArticleStatus.Pending);
        var approvedArticles = await context.Articles.CountAsync(a => a.Status == Backend.Enums.ArticleStatus.Approved);
        var rejectedArticles = await context.Articles.CountAsync(a => a.Status == Backend.Enums.ArticleStatus.Rejected);
        var totalCategories = await context.Categories.CountAsync(c => c.IsActive);

        return Ok(new
        {
            totalArticles,
            pendingArticles,
            approvedArticles,
            rejectedArticles,
            totalCategories
        });
    }
}
