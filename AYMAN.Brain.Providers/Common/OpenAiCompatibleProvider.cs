using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace AYMAN.Brain.Providers.Common;

/// <summary>
/// Shared implementation for providers that expose an OpenAI-style
/// "chat/completions" endpoint (Groq, OpenRouter, NVIDIA).
/// Subclasses only supply their name, model and any provider-specific options.
/// </summary>
public abstract class OpenAiCompatibleProvider : IAiProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    protected OpenAiCompatibleProvider(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
    }

    public abstract string ProviderName { get; }

    public abstract string ModelName { get; }

    public async Task<string> GenerateResponseAsync(
        AiRequest request,
        CancellationToken cancellationToken = default)
    {
        var payload = new Dictionary<string, object?>
        {
            ["model"] = request.Model ?? ModelName,
            ["messages"] = BuildMessages(request),
            ["temperature"] = request.Temperature,
            ["max_tokens"] = request.MaxTokens,
            ["stream"] = false
        };

        ApplyProviderOptions(payload, request);

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "chat/completions");

        httpRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);

        AddExtraHeaders(httpRequest.Headers);

        httpRequest.Content = JsonContent.Create(payload);

        using var response = await _httpClient.SendAsync(
            httpRequest,
            cancellationToken);

        string body = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // Keep the status code so the retry logic can detect temporary errors.
            throw new HttpRequestException(
                $"{ProviderName} error: {(int)response.StatusCode}. Details: {body}",
                null,
                response.StatusCode);
        }

        using var document = JsonDocument.Parse(body);

        return document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }

    /// <summary>Override to add or change payload fields.</summary>
    protected virtual void ApplyProviderOptions(
        Dictionary<string, object?> payload,
        AiRequest request)
    {
    }

    /// <summary>Override to add provider-specific headers.</summary>
    protected virtual void AddExtraHeaders(HttpRequestHeaders headers)
    {
    }

    private static List<object> BuildMessages(AiRequest request)
    {
        var messages = new List<object>();

        if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
        {
            messages.Add(new
            {
                role = "system",
                content = request.SystemPrompt
            });
        }

        foreach (var message in request.Messages)
        {
            messages.Add(new
            {
                role = message.Role,
                content = message.Content
            });
        }

        if (!string.IsNullOrWhiteSpace(request.Prompt))
        {
            messages.Add(new
            {
                role = "user",
                content = request.Prompt
            });
        }

        return messages;
    }
}
