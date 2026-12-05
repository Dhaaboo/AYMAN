
using AYMAN.Brain.Core.Models;

namespace AYMAN.Brain.Core.Interfaces;

public interface IAiProvider
{
    string ProviderName { get; }

    string ModelName { get; }

    Task<string> GenerateResponseAsync(
        AiRequest request,
        CancellationToken cancellationToken = default);
}
