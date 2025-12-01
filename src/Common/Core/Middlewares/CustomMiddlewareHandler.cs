using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Core.Middlewares
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SecurityHeadersMiddleware> _logger;
        public SecurityHeadersMiddleware(RequestDelegate next, ILogger<SecurityHeadersMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context)
        {
            // Cho pipeline phía sau xử lý trước (MVC, Razor, v.v.)
            await _next(context);
            var response = context.Response;

            if (response.HasStarted)
            {
                _logger.LogWarning("Response đã bắt đầu gửi, không thể thêm security headers.");
                return;
            }

            var headers = response.Headers;

            // Không cho browser đoán mime type
            headers["X-Content-Type-Options"] = "nosniff";

            // Chống clickjacking
            // DENY: không cho iframe luôn
            // SAMEORIGIN: chỉ cho iframe từ cùng domain
            headers["X-Frame-Options"] = "SAMEORIGIN";

            // Giảm rò rỉ referer
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

            // XSS protection (legacy – vẫn thêm cho browser cũ)
            headers["X-XSS-Protection"] = "1; mode=block";

            // Giới hạn các permission của browser (tùy app mà chỉnh)
            headers["Permissions-Policy"] =
                "geolocation=(), microphone=(), camera=(), payment=()";

            // Chỉ thêm HSTS khi request đang là HTTPS
            if (string.Equals(context.Request.Scheme, "https", StringComparison.OrdinalIgnoreCase))
            {
                // HSTS không chặn HTTP, nhưng bảo browser ưu tiên HTTPS sau khi đã truy cập bằng HTTPS
                headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";
            }

            // Nếu muốn, có thể thêm Content-Security-Policy (CSP) ở đây
            // Cẩn thận, CSP sai có thể làm vỡ UI
            // headers["Content-Security-Policy"] =
            //     "default-src 'self'; script-src 'self'; style-src 'self'; object-src 'none';";
        }
    }
    public static class SecurityHeadersMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SecurityHeadersMiddleware>();
        }
    }
}
