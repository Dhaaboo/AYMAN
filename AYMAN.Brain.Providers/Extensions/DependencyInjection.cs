using AYMAN.Brain.Core.Extensions;
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Providers.Cloudflare;
using AYMAN.Brain.Providers.Gemini;
using AYMAN.Brain.Providers.Groq;
using AYMAN.Brain.Providers.Nvidia;
using AYMAN.Brain.Providers.OpenRouter;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AYMAN.Brain.Providers.Extensions;

public static class DependencyInjection
{
    private const string NvidiaBaseUrl = "https://integrate.api.nvidia.com/v1/";

    public static IServiceCollection AddAymanProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAymanBrain();

        // HTTP-based providers
        AddHttpProvider<GroqProvider>(services, "https://api.groq.com/openai/v1/");
        AddHttpProvider<OpenRouterProvider>(services, "https://openrouter.ai/api/v1/");
        AddHttpProvider<CloudflareProvider>(services, "https://api.cloudflare.com/client/v4/");
        AddHttpProvider<NvidiaKimiProvider>(services, NvidiaBaseUrl);
        AddHttpProvider<NvidiaNemotronSuperVlProvider>(services, NvidiaBaseUrl);
        AddHttpProvider<NvidiaNemotronBoltProvider>(services, NvidiaBaseUrl);

        // SDK-based provider
        services.AddScoped<GeminiProvider>();

        // Expose every provider as IAiProvider
        AddAiProvider<GroqProvider>(services);
        AddAiProvider<GeminiProvider>(services);
        AddAiProvider<OpenRouterProvider>(services);
        AddAiProvider<CloudflareProvider>(services);
        AddAiProvider<NvidiaKimiProvider>(services);
        AddAiProvider<NvidiaNemotronSuperVlProvider>(services);
        AddAiProvider<NvidiaNemotronBoltProvider>(services);

        return services;
    }

    private static void AddHttpProvider<TProvider>(
        IServiceCollection services,
        string baseUrl)
        where TProvider : class
    {
        services.AddHttpClient<TProvider>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
        });
    }

    private static void AddAiProvider<TProvider>(
        IServiceCollection services)
        where TProvider : class, IAiProvider
    {
        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<TProvider>());
    }
}
