using Core.Interface;
using Infrastructure.Repositories;

namespace CoreMaster.API.Configures
{
    public class ServiceConfigure
    {
        public static void Configure(WebApplicationBuilder builder)
        {
            // Cấu hình các tùy chọn khác...
            #region AddScoped
            //builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion
        }
    }
}
