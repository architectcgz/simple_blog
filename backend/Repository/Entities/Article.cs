using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Enums;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository.Entities;

[Table("articles")]
public class Article
{
    [Key]
    [Comment("文章ID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(36)]
    [Comment("文章UUID（对外暴露）")]
    public string Uuid { get; set; } = string.Empty;

    [MaxLength(36)]
    [Comment("作者用户UUID")]
    public string? UserUuid { get; set; }

    [Comment("作者用户对象")]
    public User? User { get; set; }
        
    [Required]
    [StringLength(30)]
    [Comment("文章标题")]
    public string Title { get; set; } = string.Empty;
        
    [Required]
    [Comment("文章内容")]
    public string Content { get; set; } = string.Empty;

    [StringLength(50)]
    [Comment("文章摘要")]
    public string? Summary { get; set; }
        
    [Comment("内容类型")]
    public ContentType ContentType { get; set; } = ContentType.Markdown;
        
    [Comment("文章状态")]
    public ArticleStatus Status { get; set; } = ArticleStatus.Pending;

    [MaxLength(36)]
    [Comment("分类UUID")]
    public string? CategoryUuid { get; set; }
    
    [Comment("分类对象")]
    public Category? Category { get; set; }

    [Comment("浏览次数")]
    public int ViewCount { get; set; } = 0;

    [Comment("是否已删除（软删除）")]
    public bool IsDeleted { get; set; } = false;
        
    [Comment("创建时间")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    [Comment("更新时间")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
    [Comment("发布时间")]
    public DateTime? PublishedAt { get; set; }
}