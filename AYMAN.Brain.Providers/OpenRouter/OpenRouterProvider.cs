using AYMAN.Brain.Providers.Common;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;

namespace AYMAN.Brain.Providers.OpenRouter;

public class OpenRouterProvider : OpenAiCompatibleProvider
{
    public OpenRouterProvider(
        HttpClient httpClient,
        IConfiguration configuration)
        : base(
            httpClient,
            configuration["OpenRouter:ApiKey"]
                ?? throw new InvalidOperationException("OpenRouter API Key lama helin."))
    {
    }

    public override string ProviderName => "OpenRouter";

    public override string ModelName => "openrouter/free";

    protected override void AddExtraHeaders(HttpRequestHeaders headers)
    {
        headers.Add("HTTP-Referer", "https://ayman.ai");
        headers.Add("X-Title", "AYMAN AI Brain");
    }
}
