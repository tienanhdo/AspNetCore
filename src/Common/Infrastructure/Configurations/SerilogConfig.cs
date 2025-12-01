using Serilog;
using Serilog.Events;

namespace Infrastructure.Configurations
{
    public static class SerilogConfig
    {
        public static void AddSerilog()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()  // Đặt mức độ log mặc định là Information
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning) // giảm noise từ Microsoft
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
                .Enrich.FromLogContext()  // Thêm thông tin từ LogContext (như HTTP request)
                .WriteTo.Console()  // Ghi log ra Console
                .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day).CreateLogger();  // Ghi log ra File, tạo file mới mỗi ngày
        }
    }
}
