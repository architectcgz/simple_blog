using Backend.Models.DTOs.Category.Requests;
using Backend.Models.DTOs.Category.Responses;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin/categories")]
public class AdminCategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAllCategories()
    {
        var categories = await service.GetAllCategories();

        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> CreateCategory([FromBody] CreateCategoryRequest createDto)
    {
        try
        {
            var category = await service.CreateCategory(createDto);
            return CreatedAtAction(nameof(GetAllCategories), new { uuid = category.Uuid }, category);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{uuid}")]
    public async Task<IActionResult> UpdateCategory(string uuid, [FromBody] CreateCategoryRequest updateDto)
    {
        try
        {
            await service.UpdateCategory(uuid, updateDto);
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

    [HttpDelete("{uuid}")]
    public async Task<IActionResult> DeleteCategory(string uuid)
    {
        try
        {
            await service.DeleteCategory(uuid);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}