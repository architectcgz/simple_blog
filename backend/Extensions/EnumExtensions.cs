using Backend.Models.Enums;

namespace Backend.Extensions;

/// <summary>
/// 枚举扩展方法
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// 将字符串转换为UserType枚举
    /// </summary>
    public static UserType ToUserType(this string value)
    {
        return Enum.TryParse<UserType>(value, true, out var result) 
            ? result 
            : throw new ArgumentException($"Invalid UserType value: {value}");
    }
    
    /// <summary>
    /// 将字符串转换为UserRole枚举
    /// </summary>
    public static UserRole ToUserRole(this string value)
    {
        return Enum.TryParse<UserRole>(value, true, out var result) 
            ? result 
            : throw new ArgumentException($"Invalid UserRole value: {value}");
    }
    
    /// <summary>
    /// 安全地将字符串转换为UserType枚举
    /// </summary>
    public static bool TryParseUserType(this string value, out UserType userType)
    {
        return Enum.TryParse(value, true, out userType);
    }
    
    /// <summary>
    /// 安全地将字符串转换为UserRole枚举
    /// </summary>
    public static bool TryParseUserRole(this string value, out UserRole userRole)
    {
        return Enum.TryParse(value, true, out userRole);
    }
}
