using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Category.Responses;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetCategories()
    {
        var categories = await service.GetActiveCategories();

        return Ok(categories);
    }
    
    [HttpGet("{uuid}/articles")]
    public async Task<ActionResult<IEnumerable<ArticleResponse>>> GetCategoryArticles(string uuid)
    {
        var articles = await service.GetCategoryArticles(uuid);

        return Ok(articles);
    }
}