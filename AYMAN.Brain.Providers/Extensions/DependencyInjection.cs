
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

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<GroqProvider>());

        // Gemini
        services.AddHttpClient<GeminiProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://generativelanguage.googleapis.com/v1beta/");
        });

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<GeminiProvider>());

        // OpenRouter
        services.AddHttpClient<OpenRouterProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://openrouter.ai/api/v1/");
        });

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<OpenRouterProvider>());

        // Cloudflare
        services.AddHttpClient<CloudflareProvider>(client =>
        {
            client.BaseAddress = new Uri(
                "https://api.cloudflare.com/client/v4/");
        });

        services.AddScoped<IAiProvider>(
            provider => provider.GetRequiredService<CloudflareProvider>());

        // NVIDIA Kimi
        services.AddHttpClient<NvidiaKimiProvider>(client =>
        {
            client.BaseAddress = new Uri("https://integrate.api.nvidia.com/v1/");
        });

        services.AddScoped<IAiProvider>(provider => provider.GetRequiredService<NvidiaKimiProvider>());

        // NVIDIA Nemotron Super VL
        services.AddHttpClient<NvidiaNemotronSuperVlProvider>(client =>
        {
            client.BaseAddress = new Uri("https://integrate.api.nvidia.com/v1/");
        });

        services.AddScoped<IAiProvider>(provider => provider.GetRequiredService<NvidiaNemotronSuperVlProvider>());

        // NVIDIA Nemotron Bolt
        services.AddHttpClient<NvidiaNemotronBoltProvider>(client =>
        {
            client.BaseAddress = new Uri("https://integrate.api.nvidia.com/v1/");
        });
        services.AddScoped<IAiProvider>(provider => provider.GetRequiredService<NvidiaNemotronBoltProvider>());
        return services;
    }
}
