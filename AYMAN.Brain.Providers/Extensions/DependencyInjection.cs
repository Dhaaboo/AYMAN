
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
    public static IServiceCollection AddAymanProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAymanBrain();

        // Groq
        services.AddHttpClient<GroqProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://api.groq.com/openai/v1/");
        });

        // Gemini SDK
        services.AddScoped<GeminiProvider>();

        // OpenRouter
        services.AddHttpClient<OpenRouterProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://openrouter.ai/api/v1/");
        });

        // Cloudflare
        services.AddHttpClient<CloudflareProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://api.cloudflare.com/client/v4/");
        });

        // NVIDIA Kimi
        services.AddHttpClient<NvidiaKimiProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://integrate.api.nvidia.com/v1/");
        });

        // NVIDIA Nemotron Super VL
        services.AddHttpClient<NvidiaNemotronSuperVlProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://integrate.api.nvidia.com/v1/");
        });

        // NVIDIA Nemotron Bolt
        services.AddHttpClient<NvidiaNemotronBoltProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://integrate.api.nvidia.com/v1/");
        });

        // Register all AI providers
        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<GroqProvider>());

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<GeminiProvider>());

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<OpenRouterProvider>());

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<CloudflareProvider>());

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<NvidiaKimiProvider>());

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<NvidiaNemotronSuperVlProvider>());

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<NvidiaNemotronBoltProvider>());

        return services;
    }
}
