using Core.Interfaces.Services;
using Core.Options;
using Core.Services;
using Data.DbContexts.MainContext;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrossCutting.IoC;

public static class DependencyInjection
{
    public static void RegisterServices(this IServiceCollection services, IConfiguration configuration)
    {
        #region DbContexts

        services.AddMainDb(configuration);

        #endregion

        #region Options

        services.AddOptions<LogServiceOptions>()
            .BindConfiguration(LogServiceOptions.sectionKey)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<SeleniumOptions>()
            .BindConfiguration(SeleniumOptions.sectionKey)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        #endregion

        #region Services

        services.AddTransient<ISeleniumService, SeleniumService>();
        services.AddScoped<ILogService, LogService>();

        #endregion
    }
}