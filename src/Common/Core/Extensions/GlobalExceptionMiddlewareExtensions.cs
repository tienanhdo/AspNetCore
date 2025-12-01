using Core.Exceptions;
using Core.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Context;

namespace Core.Extensions
{
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalException(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionHandler>();
        }
    }

    public class GlobalExceptionHandler : IExceptionFilter
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(IWebHostEnvironment env, ILogger<GlobalExceptionHandler> logger)
        {
            _env = env;
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            var ex = context.Exception;

            // Full message + stacktrace + inner exception
            var developerMessage = ex.BuildFullErrorMessage();

            _logger.LogError(new EventId(ex.HResult), ex, developerMessage);

            // Lấy username để log
            var userName = context.HttpContext.User.Identity?.IsAuthenticated == true ? context.HttpContext.User.Identity.Name : "Guest";

            LogContext.PushProperty("UserName", userName);
            // Nếu cần IP thì thêm: LogContext.PushProperty("IP", ip);

            ApiResult<object> json;

            // 400 - BusinessException
            if (ex is BusinessException bex)
            {
                json = new ApiResult<object>(StatusCodes.Status400BadRequest, bex.Message, new List<string> { bex.Message }, developerMessage);
                context.HttpContext.Response.StatusCode = json.StatusCode;
                context.Result = new BadRequestObjectResult(json);
                Log.Logger.Warning(developerMessage);
            }
            // 403 - UnauthorizedAccessException
            else if (ex is UnauthorizedAccessException)
            {
                json = new ApiResult<object>(StatusCodes.Status403Forbidden, ex.Message, new List<string> { ex.Message }, developerMessage);
                context.HttpContext.Response.StatusCode = json.StatusCode;
                context.Result = new ObjectResult(json)
                {
                    StatusCode = json.StatusCode
                };
                Log.Logger.Warning(developerMessage);
            }
            // 500 - Lỗi hệ thống
            else
            {
                json = new ApiResult<object>(StatusCodes.Status500InternalServerError, "Đã xảy ra lỗi hệ thống", new List<string> { ex.Message }, developerMessage);
                context.HttpContext.Response.StatusCode = json.StatusCode;
                context.Result = new ObjectResult(json)
                {
                    StatusCode = json.StatusCode
                };
                Log.Logger.Error(developerMessage);
            }

            context.ExceptionHandled = true;
            // Kiểm tra và xoá các header không mong muốn
            if (context.HttpContext.Response.Headers.ContainsKey("Location"))
            {
                context.HttpContext.Response.Headers.Remove("Location");
            }
            if (context.HttpContext.Response.Headers.ContainsKey("x-frame-options"))
            {
                context.HttpContext.Response.Headers.Remove("x-frame-options");
            }
            if (context.HttpContext.Response.Headers.ContainsKey("Set-Cookie"))
            {
                context.HttpContext.Response.Headers.Remove("Set-Cookie");
            }
        }
    }
}

