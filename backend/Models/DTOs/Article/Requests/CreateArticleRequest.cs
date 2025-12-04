using Backend.Enums;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models.DTOs.Article.Requests;

/// <summary>
/// 创建文章请求
/// </summary>
public class CreateArticleRequest
{
    [Required(ErrorMessage = "文章标题不能为空")]
    [StringLength(30, MinimumLength = 1, ErrorMessage = "文章标题长度必须在1-30个字符之间")]
    public string Title { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "文章内容不能为空")]
    public string Content { get; set; } = string.Empty;
    
    public ContentType ContentType { get; set; } = ContentType.Markdown;
    public string? CategoryUuid { get; set; }
    public string? UserUuid { get; set; }
}
