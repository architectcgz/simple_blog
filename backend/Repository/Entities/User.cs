using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository.Entities;

[Table("users")]
public class User
{
        [Key]
        [Comment("用户ID")]
        public int Id { get; set; }

        [Required]
        [MaxLength(36)]
        [Comment("用户UUID（对外暴露）")]
        public string Uuid { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        [Comment("用户名")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Comment("邮箱")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Comment("密码哈希")]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(15)]
        [Comment("昵称")]
        public string? NickName { get; set; }

        [MaxLength(500)]
        [Comment("个人简介")]
        public string? Bio { get; set; }

        [MaxLength(255)]
        [Comment("头像URL")]
        public string? AvatarUrl { get; set; }

        [Comment("创建时间")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Comment("更新时间")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Comment("是否激活")]
        public bool IsActive { get; set; } = true;

        [Comment("是否删除")]
        public bool IsDeleted { get; set; } = false;

    // 导航属性
    [Comment("用户的文章列表")]
    public ICollection<Article> Articles { get; set; } = new List<Article>();
}
