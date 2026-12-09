
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace AYMAN.Brain.Providers.Cloudflare;

public class CloudflareProvider : IAiProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _accountId;
    private readonly string _apiToken;

    public string ProviderName => "Cloudflare";

    public string ModelName =>
        "@cf/meta/llama-3.3-70b-instruct-fp8-fast";

    public CloudflareProvider(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _accountId = configuration["Cloudflare:AccountId"]
            ?? throw new InvalidOperationException(
                "Cloudflare Account ID lama helin.");

        _apiToken = configuration["Cloudflare:ApiToken"]
            ?? throw new InvalidOperationException(
                "Cloudflare API Token lama helin.");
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
            messages,
            temperature = request.Temperature,
            max_tokens = request.MaxTokens,
            stream = false
        };

        var endpoint =
            $"accounts/{_accountId}/ai/run/{ModelName}";

        using var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            endpoint);

        httpRequest.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                _apiToken);

        httpRequest.Content = JsonContent.Create(payload);

        using var response = await _httpClient.SendAsync(
            httpRequest,
            cancellationToken);

        string result = await response.Content.ReadAsStringAsync(
            cancellationToken);

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(result);

        return document.RootElement
            .GetProperty("result")
            .GetProperty("response")
            .GetString() ?? string.Empty;
    }
}
