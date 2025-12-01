using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Migration.Configures
{
    public class ConfigurationLoader
    {
        public static IConfiguration LoadSharedConfiguration()
        {
            // Lấy đường dẫn thư mục Common\Infrastructure từ thư mục hiện tại
            string fullPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".."));
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            // Build cấu hình từ sharedsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(fullPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            return configuration;
        }

        public static IConfiguration AddSharedConfiguration(IServiceCollection services)
        {
            var configuration = LoadSharedConfiguration();
            services.AddSingleton<IConfiguration>(configuration);
            return configuration;
        }
    }
}
