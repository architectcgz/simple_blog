using Backend.Models;
using Backend.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace Backend.Filters;

/// <summary>
/// 全局异常过滤器
/// </summary>
public class GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IWebHostEnvironment env)
    : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var exception = context.Exception;
        
        // 记录异常日志
        logger.LogError(exception, "发生未处理的异常: {Message}", exception.Message);

        // 根据异常类型返回不同的状态码和消息
        var (statusCode, message, errorCode) = exception switch
        {
            // 自定义业务异常
            NotFoundException ex => (HttpStatusCode.NotFound, ex.Message, ex.ErrorCode),
            AlreadyExistsException ex => (HttpStatusCode.Conflict, ex.Message, ex.ErrorCode),
            ValidationException ex => (HttpStatusCode.BadRequest, ex.Message, ex.ErrorCode),
            UnauthorizedException ex => (HttpStatusCode.Unauthorized, ex.Message, ex.ErrorCode),
            ForbiddenException ex => (HttpStatusCode.Forbidden, ex.Message, ex.ErrorCode),
            ConflictException ex => (HttpStatusCode.Conflict, ex.Message, ex.ErrorCode),
            Exceptions.InvalidOperationException ex => (HttpStatusCode.BadRequest, ex.Message, ex.ErrorCode),
            BusinessException ex => (HttpStatusCode.BadRequest, ex.Message, ex.ErrorCode),
            
            // 系统异常（子类异常必须放在父类异常之前）
            KeyNotFoundException => (HttpStatusCode.NotFound, "请求的资源不存在", "NOT_FOUND"),
            ArgumentNullException => (HttpStatusCode.BadRequest, "参数不能为空", "NULL_ARGUMENT"),
            ArgumentException => (HttpStatusCode.BadRequest, exception.Message, "INVALID_ARGUMENT"),
            System.InvalidOperationException => (HttpStatusCode.BadRequest, exception.Message, "INVALID_OPERATION"),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "未授权的访问", "UNAUTHORIZED"),
            _ => (HttpStatusCode.InternalServerError, "服务器内部错误", "INTERNAL_ERROR")
        };

        // 构建错误响应
        object? details = null;
        
        // 开发环境下返回详细错误信息
        if (env.IsDevelopment())
        {
            details = new
            {
                Type = exception.GetType().Name,
                Message = exception.Message,
                StackTrace = exception.StackTrace
            };
        }

        var response = new ErrorResponse(message, errorCode, details);

        context.Result = new ObjectResult(response)
        {
            StatusCode = (int)statusCode
        };

        context.ExceptionHandled = true;
    }
}
