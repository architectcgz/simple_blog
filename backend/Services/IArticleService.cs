using Backend.Models.DTOs.Article.Requests;
using Backend.Models.DTOs.Article.Responses;
using Backend.Models.DTOs.Common;

namespace Backend.Services;

public interface IArticleService
{
    Task<PagedResponse<ArticleResponse>> GetApprovedArticles(string? categoryUuid, int page, int pageSize);
    Task<ArticleResponse?> GetApprovedArticleByUuid(string uuid);
    Task<ArticleResponse?> GetArticleByUuid(string uuid); // 管理员通过UUID查看文章
    Task<ArticleResponse> CreateArticle(CreateArticleRequest dto);
    Task<ArticleListResponse> GetAllArticles(string? status, string? category, string? search, int page, int pageSize);
    Task ApproveArticle(string uuid, ApproveArticleRequest request);
    Task RejectArticle(string uuid);
    Task DeleteArticle(string uuid);
    Task<bool> IncrementViewCount(string uuid, string ipAddress, string? userUuid = null);
}