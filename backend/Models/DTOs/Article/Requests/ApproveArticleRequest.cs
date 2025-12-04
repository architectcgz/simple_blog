namespace Backend.Models.DTOs.Article.Requests;

/// <summary>
/// 审批文章请求
/// </summary>
public class ApproveArticleRequest
{
    public string? CategoryUuid { get; set; }
}
