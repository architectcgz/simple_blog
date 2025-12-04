namespace Backend.Constants;

/// <summary>
/// 缓存键常量
/// </summary>
public static class CacheKeys
{
    /// <summary>
    /// 文章缓存键前缀
    /// </summary>
    public const string ArticlePrefix = "article:";
    
    /// <summary>
    /// 文章列表缓存键前缀
    /// </summary>
    public const string ArticleListPrefix = "article:list:";
    
    /// <summary>
    /// 分类缓存键前缀
    /// </summary>
    public const string CategoryPrefix = "category:";
    
    /// <summary>
    /// 分类列表缓存键前缀
    /// </summary>
    public const string CategoryListPrefix = "category:list:";
    
    /// <summary>
    /// 激活的分类列表缓存键
    /// </summary>
    public const string ActiveCategoriesKey = "category:list:active";
    
    /// <summary>
    /// 所有分类列表缓存键
    /// </summary>
    public const string AllCategoriesKey = "category:list:all";
    
    /// <summary>
    /// 用户缓存键前缀
    /// </summary>
    public const string UserPrefix = "user:";
    
    /// <summary>
    /// 生成文章缓存键
    /// </summary>
    public static string Article(string uuid) => $"{ArticlePrefix}{uuid}";
    
    /// <summary>
    /// 生成文章列表缓存键
    /// </summary>
    public static string ArticleList(string? categoryUuid, int page, int pageSize) 
        => $"{ArticleListPrefix}{categoryUuid ?? "all"}:{page}:{pageSize}";
    
    /// <summary>
    /// 生成分类缓存键
    /// </summary>
    public static string Category(string uuid) => $"{CategoryPrefix}{uuid}";
    
    /// <summary>
    /// 生成用户缓存键
    /// </summary>
    public static string User(string uuid) => $"{UserPrefix}{uuid}";
}
