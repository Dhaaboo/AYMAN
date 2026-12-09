
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using Google.GenAI;
using Microsoft.Extensions.Configuration;

namespace AYMAN.Brain.Providers.Gemini;

public class GeminiProvider : IAiProvider
{
    private readonly Client _client;

    public string ProviderName => "Gemini";

    //public string ModelName => "gemini-3.8-flash";
    public string ModelName => "gemini-3.5-flash-lite";

    public GeminiProvider(IConfiguration configuration)
    {
        var apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API Key lama helin.");

        _client = new Client(apiKey: apiKey);
    }

    public async Task<string> GenerateResponseAsync(
        AiRequest request,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<string>();

        if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
        {
            messages.Add(
                "SYSTEM INSTRUCTIONS:\n" + request.SystemPrompt);
        }

        foreach (var message in request.Messages)
        {
            messages.Add(
                $"{message.Role.ToUpperInvariant()}:\n{message.Content}");
        }

        if (!string.IsNullOrWhiteSpace(request.Prompt))
        {
            messages.Add("USER:\n" + request.Prompt);
        }

        var contents = string.Join("\n\n", messages);

        var response = await _client.Models.GenerateContentAsync(
            model: request.Model ?? ModelName,
            contents: contents);

        var answer = response.Text;

        if (string.IsNullOrWhiteSpace(answer))
        {
            throw new InvalidOperationException(
                "Gemini jawaab madhan ayuu soo celiyey.");
        }

        return answer;
    }
}
