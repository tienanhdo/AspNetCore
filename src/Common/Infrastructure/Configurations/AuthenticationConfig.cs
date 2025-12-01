using Infrastructure.AggregatesModel.Master.Identity;
using Infrastructure.EF;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Infrastructure.Configurations
{
    public static class AuthenticationConfig
    {
        public static IServiceCollection AddAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthorization();

            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequireDigit = false; //Không yêu cầu mật khẩu phải chứa số (chữ số từ 0-9).
                options.Password.RequiredLength = 6; //Mật khẩu cần có tối thiểu 6 ký tự.
                options.Password.RequireNonAlphanumeric = false; //Không yêu cầu mật khẩu phải chứa ký tự đặc biệt (ví dụ: @, #, !, v.v.).
                options.Password.RequireUppercase = false; //Không yêu cầu mật khẩu phải có ký tự chữ hoa (ví dụ: A, B, C, v.v.).
                options.Password.RequireLowercase = false; // Không yêu cầu mật khẩu phải có ký tự chữ thường (ví dụ: a, b, c, v.v.).

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // Thời gian khoá mặc định: 5 phút
                options.Lockout.MaxFailedAccessAttempts = 5; // Số lần thất bại tối đa trước khi khoá tài khoản
                options.Lockout.AllowedForNewUsers = true; // Cho phép khoá tài khoản của người dùng mới
            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            services.Configure<SecurityStampValidatorOptions>(options =>
            {
                // enables immediate logout, after updating the user's stat.
                options.ValidationInterval = TimeSpan.Zero;
            });

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {

                options.IncludeErrorDetails = true;
                options.RefreshOnIssuerKeyNotFound = true;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters // cấu hình các tham số xác thực JWT Token
                {
                    ValidateIssuer = true,//xác thực rằng Issuer và Audience của JWT Token có thể được đáp ứng bởi ứng dụng
                    ValidateAudience = true,//xác thực rằng Audience của JWT Token có thể được đáp ứng bởi ứng dụng
                    ValidateLifetime = true,// để đảm bảo rằng thời gian sống của JWT Token không hết hạn
                    ValidateIssuerSigningKey = true,//xác thực chữ ký của JWT Token bằng SymmetricSecurityKey được tạo từ chuỗi ký tự Key trong file cấu hình appsettings.json.
                    ValidIssuer = configuration["Jwt:Issuer"],// được thiết lập để chỉ định Issuer hợp lệ của JWT Token. Chúng được đặt là giá trị của thuộc tính "Jwt:Issuer" trong file appsettings.json.
                    ValidAudience = configuration["Jwt:Audience"],// được thiết lập để chỉ định Audience hợp lệ của JWT Token. Chúng được đặt là giá trị của thuộc tính "Jwt:Issuer" trong file appsettings.json.
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"])),// được thiết lập bằng SymmetricSecurityKey được tạo từ chuỗi ký tự Key trong file cấu hình appsettings.json.
                };
                // Bật SignalR hỗ trợ JWT
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        var a = path.Value;
                        if (!string.IsNullOrEmpty(accessToken) && (path.StartsWithSegments("/userHub") || path.StartsWithSegments("/messageHub")))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            return services;
        }
    }
}
