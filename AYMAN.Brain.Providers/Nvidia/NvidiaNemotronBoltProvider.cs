
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AYMAN.Brain.Providers.Nvidia;

public class NvidiaNemotronBoltProvider : IAiProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public string ProviderName => "NVIDIA Nemotron Bolt";

    public string ModelName =>
        "nvidia/nemotron-3.5-bolt-e4b";

    public NvidiaNemotronBoltProvider(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _apiKey = configuration["Nvidia:ApiKey"]
            ?? throw new InvalidOperationException(
                "NVIDIA API Key lama helin.");
    }

    public async Task<string> GenerateResponseAsync(
        AiRequest request,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<object>();

        // System prompt
        if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
        {
            messages.Add(new
            {
                role = "system",
                content = request.SystemPrompt
            });
        }

        // Previous conversation messages
        foreach (var message in request.Messages)
        {
            messages.Add(new
            {
                role = message.Role,
                content = message.Content
            });
        }

        // Current user message
        if (!string.IsNullOrWhiteSpace(request.Prompt))
        {
            messages.Add(new
            {
                role = "user",
                content = request.Prompt
            });
        }

        var payload = new
        {
            model = request.Model ?? ModelName,
            messages,
            temperature = 1.0,
            top_p = 0.95,
            max_tokens = Math.Max(request.MaxTokens, 4096),
            stream = false,
            chat_template_kwargs = new
            {
                enable_thinking = true
            }
        };

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "chat/completions");

        httpRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);

        httpRequest.Content = JsonContent.Create(payload);

        using var response = await _httpClient.SendAsync(
            httpRequest,
            cancellationToken);

        string result = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"NVIDIA Nemotron Bolt Error: " +
                $"{(int)response.StatusCode}. Details: {result}",
                null,
                response.StatusCode);
        }

        using var document = JsonDocument.Parse(result);

        return document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }
}
