
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AYMAN.Brain.Core.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddAymanBrain(
        this IServiceCollection services)
    {
        services.AddScoped<AiBrainService>();
        services.AddScoped<AiModelSelector>();
        services.AddScoped<AiProviderRegistry>();

        return services;
    }
}
