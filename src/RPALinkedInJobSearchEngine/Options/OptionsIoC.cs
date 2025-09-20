using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RPALinkedInJobSearchEngine.Options;

public static class OptionsIoC
{
    public static void AddOptionsIoC(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<LinkedInOptions>()
            .BindConfiguration(LinkedInOptions.sectionKey)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<SchedulerOptions>()
            .BindConfiguration(SchedulerOptions.sectionKey)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}