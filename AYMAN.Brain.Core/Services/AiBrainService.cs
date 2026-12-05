
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using System.Diagnostics;

namespace AYMAN.Brain.Core.Services;

public class AiBrainService
{
    private readonly IEnumerable<IAiProvider> _providers;

    public AiBrainService(IEnumerable<IAiProvider> providers)
    {
        _providers = providers;
    }

    public async Task<AiResponse> GenerateAsync(
        AiRequest request,
        string providerName,
        CancellationToken cancellationToken = default)
    {
        var provider = _providers.FirstOrDefault(
            p => p.ProviderName.Equals(
                providerName,
                StringComparison.OrdinalIgnoreCase));

        if (provider is null)
        {
            return new AiResponse
            {
                ProviderName = providerName,
                IsSuccessful = false,
                ErrorMessage = $"Provider '{providerName}' lama helin."
            };
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            string answer = await provider.GenerateResponseAsync(
                request,
                cancellationToken);

            stopwatch.Stop();

            return new AiResponse
            {
                ProviderName = provider.ProviderName,
                ModelName = provider.ModelName,
                Content = answer,
                IsSuccessful = true,
                Duration = stopwatch.Elapsed
            };
        }
        catch (OperationCanceledException)
        {
            stopwatch.Stop();
            throw;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            return new AiResponse
            {
                ProviderName = provider.ProviderName,
                ModelName = provider.ModelName,
                IsSuccessful = false,
                ErrorMessage = ex.Message,
                Duration = stopwatch.Elapsed
            };
        }
    }
}
