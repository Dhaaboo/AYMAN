using AYMAN.Brain.Core.Models;
using AYMAN.Brain.Providers.Common;
using Microsoft.Extensions.Configuration;

namespace AYMAN.Brain.Providers.Nvidia;

public class NvidiaNemotronBoltProvider : OpenAiCompatibleProvider
{
    public NvidiaNemotronBoltProvider(
        HttpClient httpClient,
        IConfiguration configuration)
        : base(
            httpClient,
            configuration["Nvidia:ApiKey"]
                ?? throw new InvalidOperationException("NVIDIA API Key lama helin."))
    {
    }

    public override string ProviderName => "NVIDIA Nemotron Bolt";

    public override string ModelName => "nvidia/nemotron-3.5-bolt-e4b";

    protected override void ApplyProviderOptions(
        Dictionary<string, object?> payload,
        AiRequest request)
    {
        payload["temperature"] = 1.0;
        payload["top_p"] = 0.95;
        payload["max_tokens"] = Math.Max(request.MaxTokens, 4096);
        payload["chat_template_kwargs"] = new { enable_thinking = true };
    }
}
