namespace Backend.Models.DTOs.Category.Responses;

/// <summary>
/// 分类响应
/// </summary>
public class CategoryResponse
{
    /// <summary>
    /// 分类UUID
    /// </summary>
    public string Uuid { get; set; } = string.Empty;
    
    /// <summary>
    /// 分类名称
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// 分类描述
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// 父分类UUID
    /// </summary>
    public string? ParentUuid { get; set; }
    
    /// <summary>
    /// 父分类名称
    /// </summary>
    public string? ParentName { get; set; }
    
    /// <summary>
    /// 是否激活
    /// </summary>
    public bool IsActive { get; set; }
    
    /// <summary>
    /// 文章数量（已审核通过的文章）
    /// </summary>
    public int ArticleCount { get; set; }
    
    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
