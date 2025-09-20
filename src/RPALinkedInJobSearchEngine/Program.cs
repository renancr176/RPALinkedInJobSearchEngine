using Core;
using CrossCutting.IoC;
using Data.DbContexts.MainContext;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RPALinkedInJobSearchEngine.Options;
using RPALinkedInJobSearchEngine.Scheduler;
using RPALinkedInJobSearchEngine.Services;
using Serilog;

namespace RPALinkedInJobSearchEngine;

internal class Program
{
    static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .UseWindowsService(options =>
            {
                options.ServiceName = "RPALinkedInJobSearchEngine";
            })
            .ConfigureAppConfiguration((hostContext, x) =>
            {
                x.SetBasePath(hostContext.HostingEnvironment.ContentRootPath);
                x.AddJsonFile("appsettings.json", false);
                x.AddJsonFile("appsettings.Development.json", true);
            })
            .ConfigureLogging(loggingConfiguration => loggingConfiguration.ClearProviders())
            .UseSerilog((hostingContext, loggerConfiguration) => loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration))
            .ConfigureServices(static (hostContext, services) =>
            {
                services.AddHostedService<WindowsBackgroundService>();

                services.AddSingleton<IConfiguration>(hostContext.Configuration);
                services.RegisterServices(hostContext.Configuration);
                services.AddOptionsIoC(hostContext.Configuration);
                services.AddServicesIoC();
                
                Init(services.BuildServiceProvider(), hostContext.HostingEnvironment);

                services.AddScheduler(hostContext.Configuration);
            });

    private static void Init(IServiceProvider serviceProvider, IHostEnvironment environment)
    {
        if (environment?.IsProduction() ?? false)
        {
            serviceProvider.MainDbMigrate();
        }
    }
}