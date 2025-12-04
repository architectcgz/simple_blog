using Backend.Enums;
using System.Text.Json.Serialization;

namespace Backend.Models.DTOs.Article.Responses;

/// <summary>
/// 文章详情响应
/// </summary>
public class ArticleResponse
{
    public string Uuid { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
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
