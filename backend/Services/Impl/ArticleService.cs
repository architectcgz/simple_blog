using AutoMapper;
using AutoMapper.QueryableExtensions;
using Backend.Config;
using Backend.Constants;
using Backend.Enums;
using Backend.Exceptions;
using Backend.Models.DTOs.Article.Requests;
using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Common;
using Backend.Repository;
using Backend.Repository.Entities;
using Backend.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Backend.Services;

public class ArticleService(
    BlogDbContext context, 
    IMapper mapper, 
    ICacheService cacheService,
    IOptions<CacheConfig> cacheConfig,
    ILogger<ArticleService> logger) : IArticleService
{
    private readonly TimeSpan _cacheSlidingExpiration = TimeSpan.FromMinutes(cacheConfig.Value.ArticleSlidingExpirationMinutes);
    public async Task<PagedResponse<ArticleResponse>> GetApprovedArticles(string? categoryUuid, int page, int pageSize)
    {
        var query = context.Articles
            .AsNoTracking()
            .Where(a => a.Status == ArticleStatus.Approved && !a.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrEmpty(categoryUuid))
        {
            query = query.Where(a => a.CategoryUuid == categoryUuid);
        }

        var total = await query.CountAsync();
        
        // 使用 Select 投影，只查询需要的字段
        var articleDtos = await query
            .OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ArticleResponse
            {
                Uuid = a.Uuid,
                Title = a.Title,
                Content = "", // 列表不返回内容
                ContentType = a.ContentType,
                Status = a.Status,
                CategoryName = a.Category != null ? a.Category.Name : null,
                AuthorUuid = a.User != null ? a.User.Uuid : null,
                AuthorName = a.User != null ? a.User.NickName : null,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                PublishedAt = a.PublishedAt,
                ViewCount = a.ViewCount
            })
            .ToListAsync();

        return new PagedResponse<ArticleResponse>
        {
            Data = articleDtos,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ArticleResponse?> GetApprovedArticle(int id)
    {
        return await context.Articles
            .AsNoTracking()
            .Where(a => a.Id == id && a.Status == ArticleStatus.Approved && !a.IsDeleted)
            .Select(a => new ArticleResponse
            {
                Uuid = a.Uuid,
                Title = a.Title,
                Content = a.Content,
                ContentType = a.ContentType,
                Status = a.Status,
                CategoryName = a.Category != null ? a.Category.Name : null,
                AuthorUuid = a.User != null ? a.User.Uuid : null,
                AuthorName = a.User != null ? a.User.NickName : null,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                PublishedAt = a.PublishedAt,
                ViewCount = a.ViewCount
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ArticleResponse?> GetApprovedArticleByUuid(string uuid)
    {
        // 尝试从缓存获取（不包含阅读量）
        var cacheKey = CacheKeys.Article(uuid);
        var cachedArticle = cacheService.Get<ArticleResponse>(cacheKey);
        
        // 缓存未命中，从数据库查询
        if (cachedArticle == null)
        {
            cachedArticle = await context.Articles
                .AsNoTracking()
                .Where(a => a.Uuid == uuid && a.Status == ArticleStatus.Approved && !a.IsDeleted)
                .Select(a => new ArticleResponse
                {
                    Uuid = a.Uuid,
                    Title = a.Title,
                    Content = a.Content,
                    ContentType = a.ContentType,
                    Status = a.Status,
                    CategoryName = a.Category != null ? a.Category.Name : null,
                    AuthorUuid = a.User != null ? a.User.Uuid : null,
                    AuthorName = a.User != null ? a.User.NickName : null,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt,
                    PublishedAt = a.PublishedAt,
                    ViewCount = 0 // 缓存时不存储阅读量
                })
                .FirstOrDefaultAsync();

            // 如果查询到结果，存入缓存（不包含阅读量）
            if (cachedArticle != null)
            {
                cacheService.Set(cacheKey, cachedArticle, _cacheSlidingExpiration);
            }
        }
        
        // 实时获取最新的阅读量
        if (cachedArticle != null)
        {
            var viewCount = await context.Articles
                .AsNoTracking()
                .Where(a => a.Uuid == uuid)
                .Select(a => a.ViewCount)
                .FirstOrDefaultAsync();
            
            cachedArticle.ViewCount = viewCount;
        }

        return cachedArticle;
    }

    public async Task<ArticleResponse?> GetArticleByUuid(string uuid)
    {
        return await context.Articles
            .AsNoTracking()
            .Where(a => a.Uuid == uuid && !a.IsDeleted)
            .Select(a => new ArticleResponse
            {
                Uuid = a.Uuid,
                Title = a.Title,
                Content = a.Content,
                ContentType = a.ContentType,
                Status = a.Status,
                CategoryName = a.Category != null ? a.Category.Name : null,
                AuthorUuid = a.User != null ? a.User.Uuid : null,
                AuthorName = a.User != null ? a.User.NickName : null,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                PublishedAt = a.PublishedAt,
                ViewCount = a.ViewCount
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ArticleResponse> CreateArticle(CreateArticleRequest dto)
    {
        var article = new Article
        {
            Uuid = UuidGenerator.Generate(),
            Title = dto.Title,
            Content = dto.Content,
            ContentType = dto.ContentType,
            Status = ArticleStatus.Pending,
            CategoryUuid = dto.CategoryUuid,
            UserUuid = dto.UserUuid,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Articles.Add(article);
        await context.SaveChangesAsync();
        return mapper.Map<ArticleResponse>(article);
    }

    public async Task<ArticleListResponse> GetAllArticles(string? status, string? category, string? search, int page, int pageSize)
    {
        var query = context.Articles
            .AsNoTracking()
            .Where(a => !a.IsDeleted)
            .AsQueryable();

        // 状态筛选
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ArticleStatus>(status, true, out var st))
        {
            query = query.Where(a => a.Status == st);
        }

        // 分类筛选（使用UUID）
        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(a => a.CategoryUuid == category);
        }

        // 搜索筛选
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(a => a.Title.Contains(search) || a.Content.Contains(search));
        }

        var total = await query.CountAsync();
        
        var articles = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AdminArticleListItemResponse
            {
                Uuid = a.Uuid,
                Title = a.Title,
                Content = a.Content.Length > 50 ? a.Content.Substring(0, 50) : a.Content,
                ContentType = a.ContentType,
                Status = a.Status,
                CategoryName = a.Category != null ? a.Category.Name : null,
                AuthorUuid = a.User != null ? a.User.Uuid : null,
                AuthorName = a.User != null ? a.User.NickName : null,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                PublishedAt = a.PublishedAt,
                ViewCount = a.ViewCount
            })
            .ToListAsync();

        return new ArticleListResponse
        {
            Data = articles,
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task ApproveArticle(string uuid, ApproveArticleRequest request)
    {
        var article = await context.Articles.FirstOrDefaultAsync(a => a.Uuid == uuid) ?? throw new NotFoundException("文章", uuid);

        if (!string.IsNullOrEmpty(request.CategoryUuid))
        {
            var category = await context.Categories.FirstOrDefaultAsync(c => c.Uuid == request.CategoryUuid);
            if (category == null) throw new NotFoundException("分类");
            article.CategoryUuid = request.CategoryUuid;
        }

        article.Status = ArticleStatus.Approved;
        article.PublishedAt = DateTime.UtcNow;
        article.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        
        // 清除该文章的缓存
        ClearArticleCache(uuid);
    }

    public async Task RejectArticle(string uuid)
    {
        var article = await context.Articles.FirstOrDefaultAsync(a => a.Uuid == uuid) ?? throw new NotFoundException("文章", uuid);
        article.Status = ArticleStatus.Rejected;
        article.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
    }

    public async Task DeleteArticle(string uuid)
    {
        var article = await context.Articles.FirstOrDefaultAsync(a => a.Uuid == uuid && !a.IsDeleted) ?? throw new NotFoundException("文章", uuid);
        article.IsDeleted = true;
        article.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        
        // 清除该文章的缓存
        ClearArticleCache(uuid);
    }

    public async Task<bool> IncrementViewCount(string uuid, string ipAddress, string? userUuid = null)
    {
        // 检查文章是否存在且已发布
        var article = await context.Articles
            .Where(a => a.Uuid == uuid && a.Status == ArticleStatus.Approved && !a.IsDeleted)
            .FirstOrDefaultAsync();
            
        if (article == null)
        {
            return false;
        }
        
        // 防刷策略：1小时内同一IP（或用户）对同一文章只计数一次
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var userUuidKey = userUuid ?? ""; // 复合主键不能为null，用空字符串代替
        
        // 检查是否存在访问记录
        var existingView = await context.ArticleViews
            .FirstOrDefaultAsync(v => v.ArticleUuid == uuid && 
                                     v.IpAddress == ipAddress && 
                                     v.UserUuid == userUuidKey);
        
        // 如果记录存在且在1小时内，不增加阅读量
        if (existingView != null && existingView.ViewedAt > oneHourAgo)
        {
            return true; // 返回true表示请求成功，但未增加计数
        }
        
        // 如果记录不存在，创建新记录
        if (existingView == null)
        {
            var articleView = new ArticleView
            {
                ArticleUuid = uuid,
                UserUuid = userUuidKey,
                IpAddress = ipAddress,
                ViewedAt = DateTime.UtcNow
            };
            context.ArticleViews.Add(articleView);
        }
        else
        {
            // 如果记录存在但超过1小时，更新访问时间
            existingView.ViewedAt = DateTime.UtcNow;
        }
        
        // 增加阅读量
        article.ViewCount++;
        
        await context.SaveChangesAsync();
        return true;
    }
    
    /// <summary>
    /// 清除文章缓存
    /// </summary>
    private void ClearArticleCache(string uuid)
    {
        var cacheKey = CacheKeys.Article(uuid);
        cacheService.Remove(cacheKey);
        
        // 也可以清除文章列表缓存
        cacheService.RemoveByPattern(CacheKeys.ArticleListPrefix);
    }
}