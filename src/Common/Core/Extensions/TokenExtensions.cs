using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Core.Extensions
{
    public static class TokenExtensions
    {
        private static IHttpContextAccessor? _httpContextAccessor;

        public static void Configure(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public static string GetUserId()
        {
            if (_httpContextAccessor == null) return string.Empty;
            var claims = _httpContextAccessor.HttpContext?.User.Claims;
            return claims?.FirstOrDefault(c => c.Type == "UserId")?.Value;
        }

        public static string GetPhoneNumber()
        {
            if (_httpContextAccessor == null) return string.Empty;
            var claims = _httpContextAccessor.HttpContext?.User.Claims;
            return claims.FirstOrDefault(c => c.Type == "PhoneNumber")?.Value;
        }

        public static string GetEmail()
        {
            if (_httpContextAccessor == null) return string.Empty;
            var claims = _httpContextAccessor.HttpContext?.User.Claims;
            return claims.FirstOrDefault(c => c.Type == "Email")?.Value;
        }

        public static string GetFullName()
        {
            if (_httpContextAccessor == null) return string.Empty;
            var claims = _httpContextAccessor.HttpContext?.User.Claims;
            return claims.FirstOrDefault(c => c.Type == "FullName")?.Value;
        }

        public static string GetUserName()
        {
            if (_httpContextAccessor == null) return string.Empty;
            var claims = _httpContextAccessor.HttpContext?.User.Claims;
            return claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
        }

        public static bool? IsSuperAdmin()
        {
            if (_httpContextAccessor == null) return false;
            var claims = _httpContextAccessor.HttpContext?.User.Claims;
            return bool.TryParse(claims?.FirstOrDefault(c => c.Type == "IsSuperAdmin")?.Value, out var isSuperAdmin) && isSuperAdmin;
        }


        public static string GetUserAgent()
        {
            if (_httpContextAccessor == null) return "";
            // Lấy thông tin User Agent từ yêu cầu hiện tại
            string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"];
            return userAgent == null ? "" : userAgent;
        }

        public static string GetIpAddress()
        {
            if (_httpContextAccessor == null) return "";
            // Lấy thông tin User Agent từ yêu cầu hiện tại
            string ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress?.ToString();
            return ipAddress == null ? "" : ipAddress;
        }

        // Thêm các phương thức khác tương tự cho các thông tin khác trong token

        private static List<Claim> GetClaims(HttpContext httpContext)
        {
            var token = GetToken(httpContext);
            if (string.IsNullOrEmpty(token))
            {
                return new List<Claim>();
            }
            var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            try
            {
                return jwtSecurityTokenHandler.ReadJwtToken(token).Claims.ToList();
            }
            catch
            {
                return new List<Claim>();
            }
        }

        private static string GetToken(HttpContext httpContext)
        {
            if (httpContext == null)
            {
                return string.Empty;
            }

            var authHeader = httpContext.Request.Headers["Authorization"];
            if (StringValues.IsNullOrEmpty(authHeader)) return null;
            var bearerToken = authHeader.ToString().Replace("Bearer ", "");
            return bearerToken;
        }
    }
}

