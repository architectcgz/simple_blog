namespace Backend.Services;

/// <summary>
/// 缓存服务接口
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// 获取缓存
    /// </summary>
    T? Get<T>(string key);
    
    /// <summary>
    /// 设置缓存（滑动过期）
    /// </summary>
    void Set<T>(string key, T value, TimeSpan slidingExpiration);
    
    /// <summary>
    /// 设置缓存（绝对过期）
    /// </summary>
    void Set<T>(string key, T value, DateTimeOffset absoluteExpiration);
    
    /// <summary>
    /// 移除缓存
    /// </summary>
    void Remove(string key);
    
    /// <summary>
    /// 移除匹配模式的所有缓存
    /// </summary>
    void RemoveByPattern(string pattern);
}
