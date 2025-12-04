using System.Text.Json.Serialization;
using Backend.Enums;

namespace Backend.Models.DTOs.Article.Responses;

/// <summary>
/// 管理员文章列表项响应 - 用于管理后台列表展示，包含内容摘要
/// </summary>
public class AdminArticleListItemResponse
{
    public string Uuid { get; set; } = string.Empty;
    
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// 内容摘要（前50个字符）
    /// </summary>
    public string Content { get; set; } = string.Empty;
    
    [JsonPropertyName("contentType")]
    public ContentType ContentType { get; set; } = ContentType.Markdown;
    
    public ArticleStatus Status { get; set; } = ArticleStatus.Pending;
    
    [JsonPropertyName("category")]
    public string? CategoryName { get; set; }
    
    public string? AuthorUuid { get; set; }
    
    public string? AuthorName { get; set; }
    
    [JsonPropertyName("createTime")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updateTime")]
    public DateTime UpdatedAt { get; set; }
    
    [JsonPropertyName("publishTime")]
    public DateTime? PublishedAt { get; set; }
    
    public int ViewCount { get; set; } = 0;
}
