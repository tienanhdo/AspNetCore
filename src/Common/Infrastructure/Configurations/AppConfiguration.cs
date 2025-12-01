using Core.Attributes;
using Core.Extensions;
using Core.Implements;
using Core.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace Infrastructure.Configurations
{
    public class AppConfiguration
    {
        public static void ConfigureService(WebApplicationBuilder builder)
        {
            // sử dụng serilog
            builder.Host.UseSerilog();
            builder.Services.AddOptions();

            ////-------------------------------------cấu hình các setting secrets sharedsettings )----------//
            //SettingConfig.AddSetting(builder);

            //-------------------------------------cấu hình tài liệu sử dụng API (dùng cho: swagger,OpenAPI, ReDoc, Swashbuckle,...)----------//
            builder.Services.AddEndpointsApiExplorer();

            //-------------------------------------Cấu hình IHttpContextAccessor--------------------------------------------------------------//
            builder.Services.AddHttpContextAccessor();

            //-------------------------------------Cấu hình Authorization---------------------------------------------------------------------//
            AuthenticationConfig.AddAuthentication(builder.Services, builder.Configuration);

            //-------------------------------------Cấu hình Database--------------------------------------------------------------------------//
            DatabaseConfig.AddDatabase(builder.Services, builder.Configuration);

            //-------------------------------------Cấu hình Swagger---------------------------------------------------------------------------//
            SwaggerConfig.AddSwagger(builder.Services, builder.Configuration);

            //-------------------------------------Cấu hình MediatR---------------------------------------------------------------------------// 
            MediatRConfig.AddMediatR(builder.Services);

            //-------------------------------------Cấu hình RateLimiter---------------------------------------------------------------------------// 
            RateLimiterConfig.AddRatelimit(builder.Services);

            //-------------------------------------Cấu hình Controllers-----------------------------------------------------------------------//
            builder.Services.AddControllers(config =>
            {
                config.Filters.Add(new ValidateRequestAttribute());
                config.Filters.Add<GlobalExceptionHandler>(); // đăng ký filter toàn cục
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
            })
            .AddControllersAsServices();

            builder.Services.AddOpenApiDocument(); // dùng NSwag


            // ReactJs's default header name for sending the XSRF token.
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

        }
        public static void ConfigureApp(WebApplication app, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            app.UseSecurityHeaders();
            // 1. Phục vụ file tĩnh ngay từ đầu
            app.UseStaticFiles();

            // 2. Thiết lập Routing
            app.UseRouting();

            // 3. Cấu hình CORS

            var allowedHosts = app.Configuration.GetSection("AppSettings:AllowedHosts").Get<string[]>() ?? [];
            app.UseCors(options => options.WithOrigins(allowedHosts).AllowAnyMethod().AllowAnyHeader().AllowCredentials());

            // 4. Cấu hình Swagger (custom middleware)
            app.SwaggerMiddleware(configuration);

            // 5. Cấu hình Swagger cho môi trường Development
            if (app.Environment.IsDevelopment())
            {
                app.UseOpenApi();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // 6. Ghi log request HTTP (nên đặt càng sớm càng tốt sau các middleware quan trọng)
            app.UseSerilogRequestLogging();

            // 7. Cấu hình Authentication
            app.UseAuthentication();

            // 8. Cấu hình Authorization
            app.UseAuthorization();

            // 9. Map các controller xử lý request
            app.MapControllers();

            // 11. Chèn middleware rate limiting vào pipeline
            app.UseRateLimiter();

            // 12. Cấu hình các service phụ trợ
            HttpAppContext.Configure(app.Services.GetRequiredService<IHttpContextAccessor>());
            HttpAppService.Configure(app.Services);

            // 13. Cấu hình TokenExtensions
            TokenExtensions.Configure(httpContextAccessor);
        }
    }
}
