using AYMAN.Brain.Providers.Common;
using Microsoft.Extensions.Configuration;

namespace AYMAN.Brain.Providers.Groq;

public class GroqProvider : OpenAiCompatibleProvider
{
    public GroqProvider(
        HttpClient httpClient,
        IConfiguration configuration)
        : base(
            httpClient,
            configuration["Groq:ApiKey"]
                ?? throw new InvalidOperationException("Groq API Key lama helin."))
    {
    }

    public override string ProviderName => "Groq";

    public override string ModelName => "openai/gpt-oss-20b";
}
