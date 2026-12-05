
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace AYMAN.Brain.Providers.Gemini;

public class GeminiProvider : IAiProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public string ProviderName => "Gemini";

    public string ModelName => "gemini-3.8-flash";

    public GeminiProvider(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException(
                "Gemini API Key lama helin.");
    }

    public async Task<string> GenerateResponseAsync(
        AiRequest request,
        CancellationToken cancellationToken = default)
    {
        var prompt = string.IsNullOrWhiteSpace(request.SystemPrompt)
            ? request.Prompt
            : $"{request.SystemPrompt}\n\n{request.Prompt}";

        var payload = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                temperature = request.Temperature,
                maxOutputTokens = request.MaxTokens
            }
        };

        var url =
            $"models/{request.Model ?? ModelName}:generateContent?key={_apiKey}";

        using var response = await _httpClient.PostAsJsonAsync(
            url,
            payload,
            cancellationToken);

        var result = await response.Content.ReadAsStringAsync(
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(result);

        return document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? string.Empty;
    }
}
