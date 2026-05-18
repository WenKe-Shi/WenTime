using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using WenTime.Core.Exceptions;
using WenTime.Core.Models;

namespace WenTime.Infrastructure.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = HttpStatusCode.InternalServerError;
            var errorCode = "InternalServerError";
            var message = "发生了一个内部服务器错误。";

            // 根据异常类型设置相应的状态码和消息
            switch (exception)
            {
                case ApiException apiException:
                    statusCode = apiException.StatusCode;
                    errorCode = apiException.ErrorCode;
                    message = apiException.Message;
                    break;
                case InvalidOperationException _:
                    statusCode = HttpStatusCode.BadRequest;
                    errorCode = "InvalidOperation";
                    message = exception.Message;
                    break;
                case ArgumentException _:
                    statusCode = HttpStatusCode.BadRequest;
                    errorCode = "InvalidArgument";
                    message = exception.Message;
                    break;
                case UnauthorizedAccessException _:
                    statusCode = HttpStatusCode.Unauthorized;
                    errorCode = "Unauthorized";
                    message = "您没有权限访问此资源。";
                    break;
                default:
                    // 生产环境中不暴露详细错误信息
                    #if DEBUG
                    message = exception.Message;
                    #endif
                    break;
            }

            var response = new ApiErrorResponse
            {
                ErrorCode = errorCode,
                Message = message,
                TraceId = context.TraceIdentifier
            };

            // 添加详细信息（仅在开发环境中）
            #if DEBUG
            if (exception.StackTrace != null)
            {
                response.Details.Add(exception.StackTrace);
            }
            #endif

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
        }
    }
} 