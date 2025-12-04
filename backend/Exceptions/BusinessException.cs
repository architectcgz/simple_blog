namespace Backend.Exceptions;

/// <summary>
/// 业务异常基类
/// </summary>
public class BusinessException : Exception
{
    public string ErrorCode { get; set; }

    public BusinessException(string message, string errorCode = "BUSINESS_ERROR") 
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public BusinessException(string message, string errorCode, Exception innerException) 
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

/// <summary>
/// 资源未找到异常
/// </summary>
public class NotFoundException : BusinessException
{
    public NotFoundException(string resourceName) 
        : base($"{resourceName}不存在", "NOT_FOUND")
    {
    }
    
    public NotFoundException(string resourceName, string identifier) 
        : base($"{resourceName} '{identifier}' 不存在", "NOT_FOUND")
    {
    }
}

/// <summary>
/// 资源已存在异常
/// </summary>
public class AlreadyExistsException : BusinessException
{
    public AlreadyExistsException(string resourceName, string field, string value) 
        : base($"{resourceName}的{field} '{value}' 已存在", "ALREADY_EXISTS")
    {
    }
}

/// <summary>
/// 验证异常
/// </summary>
public class ValidationException : BusinessException
{
    public ValidationException(string message) 
        : base(message, "VALIDATION_ERROR")
    {
    }
}

/// <summary>
/// 权限异常
/// </summary>
public class ForbiddenException : BusinessException
{
    public ForbiddenException(string message = "无权访问此资源") 
        : base(message, "FORBIDDEN")
    {
    }
}

/// <summary>
/// 未授权异常
/// </summary>
public class UnauthorizedException : BusinessException
{
    public UnauthorizedException(string message = "未授权，请先登录") 
        : base(message, "UNAUTHORIZED")
    {
    }
}

/// <summary>
/// 操作冲突异常
/// </summary>
public class ConflictException : BusinessException
{
    public ConflictException(string message) 
        : base(message, "CONFLICT")
    {
    }
}

/// <summary>
/// 无效操作异常
/// </summary>
public class InvalidOperationException : BusinessException
{
    public InvalidOperationException(string message) 
        : base(message, "INVALID_OPERATION")
    {
    }
}
