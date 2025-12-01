using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Core.Extensions
{
    public static class IHostExtensions
    {
        public static string DatabaseName;

        //public static bool IsInKubernetes(this IHost webHost)
        //{
        //    var cfg = webHost.Services.GetService<IConfiguration>();
        //    var orchestratorType = cfg.GetValue<string>("OrchestratorType");
        //    return orchestratorType?.ToUpper() == "K8S";
        //}

        public static async Task<IHost> MigrateDbContext<TContext>(this IHost webHost, Action<TContext, IServiceProvider> seeder) where TContext : DbContext
        {
            //var underK8S = webHost.IsInKubernetes();

            using (var scope = webHost.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                var logger = services.GetRequiredService<ILogger<TContext>>();

                var context = services.GetService<TContext>();
                await InvokeSeeder(seeder, context, services);
            }

            return webHost;
        }

        private static async Task InvokeSeeder<TContext>(Action<TContext, IServiceProvider> seeder, TContext context, IServiceProvider services)
            where TContext : DbContext
        {
            try
            {
                // Nếu có migration pending thì mới migrate (không bắt buộc, nhưng đẹp)
                var pending = await context.Database.GetPendingMigrationsAsync();
                if (pending.Any())
                {
                    await context.Database.MigrateAsync();
                }

                // Chỉ chạy seeder nếu không có exception ở trên
                seeder(context, services);
            }
            catch (Exception ex)
            {
                // Ở đây có thể log lại rồi bọc exception cho rõ ràng hơn
                throw new InvalidOperationException(
                    $"Lỗi khi migrate database cho context {typeof(TContext).Name}. Chi tiết: {ex.Message}", ex);
            }
        }
    }

}
