using Backend.Config;
using Backend.Constants;
using Backend.Enums;
using Backend.Exceptions;
using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Category.Requests;
using Backend.Models.DTOs.Category.Responses;
using Backend.Repository;
using Backend.Repository.Entities;
using Backend.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Backend.Services;

public class CategoryService(
    BlogDbContext context, 
    ICacheService cacheService,
    IOptions<CacheConfig> cacheConfig) : ICategoryService
{
    private readonly TimeSpan _cacheSlidingExpiration = TimeSpan.FromMinutes(cacheConfig.Value.CategorySlidingExpirationMinutes);
    
    public async Task<List<CategoryResponse>> GetActiveCategories()
    {
        // 尝试从缓存获取
        var cacheKey = CacheKeys.ActiveCategoriesKey;
        var cachedCategories = cacheService.Get<List<CategoryResponse>>(cacheKey);
        if (cachedCategories != null)
        {
            return cachedCategories;
        }

        // 缓存未命中，从数据库查询
        var categories = await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && !c.IsDeleted)
            .GroupJoin(
                context.Articles.Where(a => a.Status == ArticleStatus.Approved),
                c => c.Uuid,
                a => a.CategoryUuid,
                (c, articles) => new { Category = c, ArticleCount = articles.Count() }
            )
            .Select(x => new CategoryResponse
            {
                Uuid = x.Category.Uuid,
                Name = x.Category.Name,
                Description = x.Category.Description,
                ParentUuid = x.Category.Parent != null ? x.Category.Parent.Uuid : null,
                ParentName = x.Category.Parent != null ? x.Category.Parent.Name : null,
                IsActive = x.Category.IsActive,
                ArticleCount = x.ArticleCount,
                CreatedAt = x.Category.CreatedAt
            }).ToListAsync();

        // 存入缓存
        cacheService.Set(cacheKey, categories, _cacheSlidingExpiration);
        return categories;
    }

    public async Task<List<ArticleResponse>> GetCategoryArticles(string uuid) => await context.Articles
        .AsNoTracking()
        .Where(a => a.Category != null && a.Category.Uuid == uuid && a.Status == ArticleStatus.Approved)
        .Select(a => new ArticleResponse
        {
            Uuid = a.Uuid,
            Title = a.Title,
            Content = a.Content,
            ContentType = a.ContentType,
            Status = a.Status,
            CategoryName = a.Category!.Name,
            AuthorUuid = a.User != null ? a.User.Uuid : null,
            AuthorName = a.User != null ? a.User.NickName : null,
            CreatedAt = a.CreatedAt,
            PublishedAt = a.PublishedAt
        }).ToListAsync();

    public async Task<CategoryResponse> CreateCategory(CreateCategoryRequest dto)
    {
        if (await context.Categories.AnyAsync(c => c.Name == dto.Name))
            throw new AlreadyExistsException("分类", "名称", dto.Name);
            
        // 如果有父分类，获取父分类的UUID
        string? parentUuid = null;
        if (dto.ParentId.HasValue)
        {
            var parent = await context.Categories.FindAsync(dto.ParentId.Value);
            parentUuid = parent?.Uuid;
        }
        
        var category = new Category
        {
            Uuid = UuidGenerator.Generate(),
            Name = dto.Name,
            Description = dto.Description,
            ParentId = dto.ParentId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        
        // 清除分类缓存
        ClearCategoryCache();
        
        return new CategoryResponse
        {
            Uuid = category.Uuid,
            Name = category.Name,
            Description = category.Description,
            ParentUuid = parentUuid,
            IsActive = category.IsActive,
            ArticleCount = 0,
            CreatedAt = category.CreatedAt
        };
    }

    public async Task<List<CategoryResponse>> GetAllCategories()
    {
        // 尝试从缓存获取
        var cacheKey = CacheKeys.AllCategoriesKey;
        var cachedCategories = cacheService.Get<List<CategoryResponse>>(cacheKey);
        if (cachedCategories != null)
        {
            return cachedCategories;
        }

        // 缓存未命中，从数据库查询
        var categories = await context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .GroupJoin(
                context.Articles.Where(a => a.Status == ArticleStatus.Approved),
                c => c.Uuid,
                a => a.CategoryUuid,
                (c, articles) => new { Category = c, ArticleCount = articles.Count() }
            )
            .Select(x => new CategoryResponse
            {
                Uuid = x.Category.Uuid,
                Name = x.Category.Name,
                Description = x.Category.Description,
                ParentUuid = x.Category.Parent != null ? x.Category.Parent.Uuid : null,
                ParentName = x.Category.Parent != null ? x.Category.Parent.Name : null,
                IsActive = x.Category.IsActive,
                ArticleCount = x.ArticleCount,
                CreatedAt = x.Category.CreatedAt
            }).ToListAsync();

        // 存入缓存
        cacheService.Set(cacheKey, categories, _cacheSlidingExpiration);
        return categories;
    }

    public async Task ToggleCategoryStatus(string uuid)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Uuid == uuid) ?? throw new NotFoundException("分类", uuid);
        category.IsActive = !category.IsActive;
        await context.SaveChangesAsync();
        
        // 清除分类缓存
        ClearCategoryCache();
    }

    public async Task UpdateCategory(string uuid, CreateCategoryRequest dto)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Uuid == uuid) ?? throw new NotFoundException("分类", uuid);
        if (await context.Categories.AnyAsync(c => c.Name == dto.Name && c.Uuid != uuid))
            throw new AlreadyExistsException("分类", "名称", dto.Name);
        category.Name = dto.Name;
        category.Description = dto.Description;
        category.ParentId = dto.ParentId;
        await context.SaveChangesAsync();
        
        // 清除分类缓存
        ClearCategoryCache();
    }

    public async Task DeleteCategory(string uuid)
    {
        var category = await context.Categories.FirstOrDefaultAsync(c => c.Uuid == uuid && !c.IsDeleted) ?? throw new NotFoundException("分类", uuid);
        if (await context.Articles.AnyAsync(a => a.CategoryUuid == category.Uuid && !a.IsDeleted))
            throw new ConflictException("该分类下存在文章，无法删除");
        category.IsDeleted = true;
        await context.SaveChangesAsync();
        
        // 清除分类缓存
        ClearCategoryCache();
    }
    
    /// <summary>
    /// 清除分类缓存
    /// </summary>
    private void ClearCategoryCache()
    {
        cacheService.RemoveByPattern(CacheKeys.CategoryListPrefix);
    }
}