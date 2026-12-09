
using AYMAN.Brain.Core.Models;

namespace AYMAN.Brain.Core.Services;

public class AiModelSelector
{
    private readonly AiProviderRegistry _registry;

    public AiModelSelector(AiProviderRegistry registry)
    {
        _registry = registry;
    }

    public IReadOnlyList<AiProviderInfo> GetAvailableModels()
    {
        return _registry
            .GetProviders()
            .Where(provider => provider.IsAvailable)
            .ToList();
    }

    public AiProviderInfo? SelectModel(string providerName)
    {
        return GetAvailableModels()
            .FirstOrDefault(provider =>
                provider.ProviderName.Equals(
                    providerName,
                    StringComparison.OrdinalIgnoreCase));
    }
}
