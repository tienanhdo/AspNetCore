using CoreMaster.API.Configures;
using Infrastructure.Configurations;
using Serilog;
try
{
    SerilogConfig.AddSerilog();
    var builder = WebApplication.CreateBuilder(args);
    AppConfiguration.ConfigureService(builder);
    ServiceConfigure.Configure(builder);
    var app = builder.Build();

    AppConfiguration.ConfigureApp(app, builder.Configuration, app.Services.GetRequiredService<IHttpContextAccessor>());
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
finally
{
    Log.CloseAndFlush();
}
