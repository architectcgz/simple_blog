namespace Backend.Config;

/// <summary>
/// 缓存配置
/// </summary>
public class CacheConfig
{
    /// <summary>
    /// 文章缓存过期时间（分钟）
    /// </summary>
    public int ArticleSlidingExpirationMinutes { get; set; } = 10;
    
    /// <summary>
    /// 分类缓存过期时间（分钟）
    /// </summary>
    public int CategorySlidingExpirationMinutes { get; set; } = 30;
    
    /// <summary>
    /// 用户缓存过期时间（分钟）
    /// </summary>
    public int UserSlidingExpirationMinutes { get; set; } = 15;
}
