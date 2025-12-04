namespace Backend.Models;

/// <summary>
/// 错误响应模型
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// 错误消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 错误代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 时间戳
    /// </summary>
    public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// 详细信息（仅开发环境）
    /// </summary>
    public object? Details { get; set; }

    public ErrorResponse(string message, string code)
    {
        Message = message;
        Code = code;
    }

    public ErrorResponse(string message, string code, object? details) : this(message, code)
    {
        Details = details;
    }
}
