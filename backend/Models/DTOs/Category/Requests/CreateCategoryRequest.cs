namespace Backend.Models.DTOs.Category.Requests;

/// <summary>
/// 创建/更新分类请求
/// </summary>
public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentId { get; set; }
}
