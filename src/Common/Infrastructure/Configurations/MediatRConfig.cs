using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Infrastructure.Configurations
{
    public static class MediatRConfig
    {
        public static void AddMediatR(this IServiceCollection services)
        {
            // Lấy và load tất cả các assembly được tham chiếu
            var assemblies = Assembly.GetEntryAssembly()?
                .GetReferencedAssemblies()
                .Select(Assembly.Load)
                .ToArray() ?? Array.Empty<Assembly>();

            // Đăng ký MediatR với các assembly đã được load
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));

        }
    }
}
