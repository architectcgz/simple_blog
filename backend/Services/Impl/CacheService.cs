using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;

namespace Backend.Services.Impl;

/// <summary>
/// 缓存服务实现
/// </summary>
public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<CacheService> _logger;
    // 用于跟踪所有缓存键，以便按模式删除
    private static readonly ConcurrentDictionary<string, byte> _cacheKeys = new();

    public CacheService(IMemoryCache memoryCache, ILogger<CacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public T? Get<T>(string key)
    {
        return _memoryCache.TryGetValue(key, out T? value) ? value : default;
    }

    public void Set<T>(string key, T value, TimeSpan slidingExpiration)
    {
        var options = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(slidingExpiration)
            .RegisterPostEvictionCallback((k, v, r, s) =>
            {
                // 缓存被移除时，从跟踪字典中删除
                _cacheKeys.TryRemove(k.ToString()!, out _);
                _logger.LogDebug("缓存已移除: {Key}, 原因: {Reason}", k, r);
            });

        _memoryCache.Set(key, value, options);
        _cacheKeys.TryAdd(key, 0);
        _logger.LogDebug("缓存已设置: {Key}, 滑动过期时间: {Expiration}", key, slidingExpiration);
    }

    public void Set<T>(string key, T value, DateTimeOffset absoluteExpiration)
    {
        var options = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(absoluteExpiration)
            .RegisterPostEvictionCallback((k, v, r, s) =>
            {
                _cacheKeys.TryRemove(k.ToString()!, out _);
                _logger.LogDebug("缓存已移除: {Key}, 原因: {Reason}", k, r);
            });

        _memoryCache.Set(key, value, options);
        _cacheKeys.TryAdd(key, 0);
        _logger.LogDebug("缓存已设置: {Key}, 绝对过期时间: {Expiration}", key, absoluteExpiration);
    }

    public void Remove(string key)
    {
        _memoryCache.Remove(key);
        _cacheKeys.TryRemove(key, out _);
        _logger.LogDebug("缓存已手动移除: {Key}", key);
    }

    public void RemoveByPattern(string pattern)
    {
        var keysToRemove = _cacheKeys.Keys
            .Where(k => k.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var key in keysToRemove)
        {
            Remove(key);
        }

        _logger.LogInformation("按模式移除缓存: {Pattern}, 移除数量: {Count}", pattern, keysToRemove.Count);
    }
}
