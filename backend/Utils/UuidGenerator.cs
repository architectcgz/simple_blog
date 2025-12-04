using UUIDNext;

namespace Backend.Utils;

/// <summary>
/// UUID生成器，使用UUIDv7
/// </summary>
public static class UuidGenerator
{
    /// <summary>
    /// 生成UUIDv7字符串
    /// </summary>
    /// <returns>UUID字符串</returns>
    public static string Generate()
    {
        return Uuid.NewSequential().ToString();
    }
}
