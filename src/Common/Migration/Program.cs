using Core.Extensions;
using Infrastructure.Configurations;
using Infrastructure.EF;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Migration.Configures;
using Serilog;

try
{
    SerilogConfig.AddSerilog();
    var builder = Host.CreateDefaultBuilder(args);
    builder.UseSerilog();
    builder.ConfigureServices((hostContext, services) =>
    {
        IConfiguration configuration = ConfigurationLoader.AddSharedConfiguration(services);
        AuthenticationConfig.AddAuthentication(services, configuration);
        DatabaseConfig.AddDatabase(services, configuration);
        services.AddScoped<ApplicationDbContextSeed>();

    });
    var host = builder.Build();
    Log.Information("Applying migrations...");
    Console.WriteLine("Applying migrations...");
    host.MigrateDbContext<ApplicationDbContext>((context, services) =>
    {
        new ApplicationDbContextSeed().SeedAsync(services, context).Wait();
    });

    Log.Information("Starting web host...");
    Console.WriteLine("Starting web host...");
    host.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}