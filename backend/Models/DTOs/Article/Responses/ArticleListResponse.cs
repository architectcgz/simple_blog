namespace Backend.Models.DTOs.Article.Responses;

/// <summary>
/// 文章列表响应，用于管理后台
/// </summary>
public class ArticleListResponse
{
    public List<AdminArticleListItemResponse> Data { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 0;
}
