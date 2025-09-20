using Microsoft.Extensions.DependencyInjection;
using RPALinkedInJobSearchEngine.Interfaces.Services;

namespace RPALinkedInJobSearchEngine.Services;

public static class ServicesIoC
{
    public static void AddServicesIoC(this IServiceCollection services)
    {
        services.AddScoped<ILinkedInService, LinkedInService>();
    }
}