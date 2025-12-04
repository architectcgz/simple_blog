using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository.Entities;

/// <summary>
/// 文章阅读记录 - 用于防止刷阅读量
/// 使用复合主键：ArticleUuid + IpAddress + UserUuid
/// </summary>
public class ArticleView
{
    [Required]
    [MaxLength(36)]
    [Comment("文章UUID")]
    public string ArticleUuid { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(45)]
    [Comment("访问者IP地址")]
    public string IpAddress { get; set; } = string.Empty;
    
    [MaxLength(36)]
    [Comment("用户UUID（已登录用户）")]
    public string? UserUuid { get; set; }
    
    [Comment("访问时间")]
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
}
