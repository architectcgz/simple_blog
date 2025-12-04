using Backend.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class BlogDbContext(DbContextOptions<BlogDbContext> options) : DbContext(options)
{
    public DbSet<Article> Articles { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<ArticleView> ArticleViews { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // 配置使用下划线命名
        optionsBuilder.UseSnakeCaseNamingConvention();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Article配置
        modelBuilder.Entity<Article>(entity =>
        {
            entity.ToTable("articles");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Uuid).IsRequired().HasMaxLength(36);
            entity.Property(e => e.UserUuid).HasMaxLength(36);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.Summary).HasMaxLength(50);
            entity.Property(e => e.ContentType).HasConversion<string>();
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.CategoryUuid).HasMaxLength(36);
            entity.Property(e => e.ViewCount).HasDefaultValue(0);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // 索引
            entity.HasIndex(e => e.Uuid).IsUnique();
            entity.HasIndex(e => e.UserUuid);
            entity.HasIndex(e => e.CategoryUuid);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.IsDeleted);
            entity.HasIndex(e => e.CreatedAt);
            
            // 分类一对多外键（使用 UUID）
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Articles)
                .HasForeignKey(e => e.CategoryUuid)
                .HasPrincipalKey(c => c.Uuid)
                .OnDelete(DeleteBehavior.SetNull);
            
            // 用户一对多外键（使用 UUID）
            entity.HasOne(e => e.User)
                .WithMany(u => u.Articles)
                .HasForeignKey(e => e.UserUuid)
                .HasPrincipalKey(u => u.Uuid)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Category配置
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categorys");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Uuid).IsRequired().HasMaxLength(36);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // 索引
            entity.HasIndex(e => e.Uuid).IsUnique();
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.IsDeleted);

            // 父子分类关系
            entity.HasOne(e => e.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Admin配置
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("admins");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Uuid).IsRequired().HasMaxLength(36);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // 索引
            entity.HasIndex(e => e.Uuid).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique(); // Email作为登录凭证，必须唯一
        });

        // User配置
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Username).IsRequired().HasMaxLength(15);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(e => e.NickName).HasMaxLength(15);
            entity.Property(e => e.Bio).HasMaxLength(500);
            entity.Property(e => e.AvatarUrl).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // 索引
            entity.HasIndex(e => e.Uuid).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.IsDeleted);
        });

        // RefreshToken配置 - 仅用于普通用户
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            
            // Token 作为主键
            entity.HasKey(e => e.Token);
            entity.Property(e => e.Token).IsRequired().HasMaxLength(500);
            
            entity.Property(e => e.UserUuid).IsRequired().HasMaxLength(36);
            entity.Property(e => e.ExpiresAt).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.IsRevoked).HasDefaultValue(false);
            
            // 索引
            entity.HasIndex(e => e.UserUuid);
            entity.HasIndex(e => e.ExpiresAt);
            
            // 用户外键关系（使用 Uuid）
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserUuid)
                .HasPrincipalKey(u => u.Uuid)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ArticleView配置
        modelBuilder.Entity<ArticleView>(entity =>
        {
            entity.ToTable("article_views");
            
            // 复合主键：文章UUID + IP地址 + 用户UUID（可空时用空字符串）
            entity.HasKey(e => new { e.ArticleUuid, e.IpAddress, e.UserUuid });
            
            entity.Property(e => e.ArticleUuid).IsRequired().HasMaxLength(36);
            entity.Property(e => e.IpAddress).IsRequired().HasMaxLength(45);
            entity.Property(e => e.UserUuid).HasMaxLength(36).HasDefaultValue("");
            entity.Property(e => e.ViewedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // 索引：用于按时间查询和清理旧记录
            entity.HasIndex(e => e.ViewedAt);
        });
    }
}