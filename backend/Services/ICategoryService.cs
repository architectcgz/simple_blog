using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Category.Requests;
using Backend.Models.DTOs.Category.Responses;

namespace Backend.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetActiveCategories();
    Task<List<ArticleResponse>> GetCategoryArticles(string uuid);
    Task<CategoryResponse> CreateCategory(CreateCategoryRequest dto);
    Task<List<CategoryResponse>> GetAllCategories();
    Task ToggleCategoryStatus(string uuid);
    Task UpdateCategory(string uuid, CreateCategoryRequest dto);
    Task DeleteCategory(string uuid);
}