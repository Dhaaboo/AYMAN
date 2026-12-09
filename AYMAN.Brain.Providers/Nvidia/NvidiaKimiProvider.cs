using AYMAN.Brain.Providers.Common;
using Microsoft.Extensions.Configuration;

namespace AYMAN.Brain.Providers.Nvidia;

public class NvidiaKimiProvider : OpenAiCompatibleProvider
{
    public NvidiaKimiProvider(
        HttpClient httpClient,
        IConfiguration configuration)
        : base(
            httpClient,
            configuration["Nvidia:ApiKey"]
                ?? throw new InvalidOperationException("NVIDIA API Key lama helin."))
    {
    }

    public override string ProviderName => "NVIDIA Kimi";

    public override string ModelName => "moonshotai/kimi-k3.1-pro";
}
