using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository.Entities;

public class Category
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(36)]
    [Comment("分类UUID（对外暴露）")]
    public string Uuid { get; set; } = string.Empty;
        
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
        
    public string? Description { get; set; }
        
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
        
    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<Article> Articles { get; set; } = new List<Article>();
        
    public bool IsActive { get; set; } = true;

    [Comment("是否已删除（软删除）")]
    public bool IsDeleted { get; set; } = false;
        
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}