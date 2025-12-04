using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository.Entities;

public class Admin
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(36)]
    [Comment("管理员UUID")]
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [StringLength(100)]
    [Comment("邮箱（登录凭证）")]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    [Comment("昵称/显示名称")]
    public string Username { get; set; } = string.Empty;
        
    [Required]
    [Comment("密码哈希")]
    public string PasswordHash { get; set; } = string.Empty;
        
    [Comment("创建时间")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    [Comment("更新时间")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}