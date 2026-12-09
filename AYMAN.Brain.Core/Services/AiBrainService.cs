
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using System.Diagnostics;
using System.Net;
using System.Text;

namespace AYMAN.Brain.Core.Services;

public class AiBrainService
{
    private readonly IEnumerable<IAiProvider> _providers;
    private readonly IDatabaseQueryService _databaseService;

    public AiBrainService(
        IEnumerable<IAiProvider> providers,
        IDatabaseQueryService databaseService)
    {
        _providers = providers;
        _databaseService = databaseService;
    }

    public async Task<AiResponse> GenerateAsync(
        AiRequest request,
        string providerName,
        CancellationToken cancellationToken = default)
    {
        var provider = _providers.FirstOrDefault(
            p => p.ProviderName.Equals(
                providerName,
                StringComparison.OrdinalIgnoreCase));

        if (provider is null)
        {
            return new AiResponse
            {
                ProviderName = providerName,
                IsSuccessful = false,
                ErrorMessage = $"Provider '{providerName}' lama helin."
            };
        }

        var searchTerm = GetSearchTerm(request.Prompt);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            await AddSearchContextAsync(
                request,
                searchTerm,
                cancellationToken);

            // Ka saar fariinta amarka raadinta chat history-ga
            request.Messages = request.Messages
                .Where(m => !IsSearchCommand(m.Content))
                .ToList();
        }
        else
        {
            await AddDatabaseContextAsync(request, cancellationToken);
        }

        Console.WriteLine($"Using provider: {provider.ProviderName}");

        var response = await ExecuteWithRetryAsync(
            provider,
            request,
            cancellationToken);

        if (response.IsSuccessful)
            return response;

        // Automatic fallback to Groq.
        if (!provider.ProviderName.Equals(
            "Groq",
            StringComparison.OrdinalIgnoreCase))
        {
            var fallbackProvider = _providers.FirstOrDefault(
                p => p.ProviderName.Equals(
                    "Groq",
                    StringComparison.OrdinalIgnoreCase));

            if (fallbackProvider is not null)
            {
                Console.WriteLine();
                Console.WriteLine(
                    $"{provider.ProviderName} failed. Switching to Groq...");

                return await ExecuteWithRetryAsync(
                    fallbackProvider,
                    request,
                    cancellationToken);
            }
        }

        return response;
    }

    private async Task AddSearchContextAsync(
        AiRequest request,
        string searchTerm,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            return;

        var conversations =
            await _databaseService.SearchConversationsAsync(
                request.UserId,
                searchTerm,
                cancellationToken);

        var messages =
            await _databaseService.SearchMessagesAsync(
                request.UserId,
                searchTerm,
                20,
                cancellationToken);

        var context = new StringBuilder();

        context.AppendLine("DATABASE SEARCH RESULTS");
        context.AppendLine($"Search term: {searchTerm}");
        context.AppendLine();
        context.AppendLine("Matching conversations:");

        if (conversations.Count == 0)
            context.AppendLine("No matching conversations.");

        foreach (var item in conversations)
            context.AppendLine($"- {item}");

        context.AppendLine();
        context.AppendLine("Matching messages:");

        if (messages.Count == 0)
            context.AppendLine("No matching messages.");

        foreach (var item in messages)
            context.AppendLine($"- {item}");

        request.SystemPrompt =
            (request.SystemPrompt ?? string.Empty) +
            "\n\n" +
            context +
            "\nAnswer using only these database results. " +
            "Do not include the search command as a result. " +
            "Do not invent records.";
    }

    private async Task AddDatabaseContextAsync(
        AiRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            return;

        var prompt = request.Prompt.Trim();

        if (string.IsNullOrWhiteSpace(prompt))
            return;

        var databaseContext = new StringBuilder();

        var asksForStatistics =
            prompt.Equals("db", StringComparison.OrdinalIgnoreCase) ||
            prompt.Contains("database statistics", StringComparison.OrdinalIgnoreCase) ||
            prompt.Contains("database stats", StringComparison.OrdinalIgnoreCase) ||
            prompt.Contains("tirada database", StringComparison.OrdinalIgnoreCase) ||
            prompt.Contains("xogta database", StringComparison.OrdinalIgnoreCase);

        if (!asksForStatistics)
            return;

        var conversations =
            await _databaseService.GetConversationCountAsync(
                request.UserId,
                cancellationToken);

        var messages =
            await _databaseService.GetMessageCountAsync(
                request.UserId,
                cancellationToken);

        var memories =
            await _databaseService.GetMemoryCountAsync(
                request.UserId,
                cancellationToken);

        databaseContext.AppendLine("REAL DATABASE STATISTICS:");
        databaseContext.AppendLine($"Conversations: {conversations}");
        databaseContext.AppendLine($"Messages: {messages}");
        databaseContext.AppendLine($"Memories: {memories}");

        request.SystemPrompt =
            (request.SystemPrompt ?? string.Empty) +
            "\n\nDATABASE INFORMATION PROVIDED BY AYMAN:\n" +
            databaseContext +
            "\nUse these real results. Do not invent statistics.";
    }

    private static string? GetSearchTerm(string prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            return null;

        string[] prefixes =
        [
            "search:",
            "search ",
            "raadi:",
            "raadi ",
            "ka raadi ",
            "find in database:"
        ];

        foreach (var prefix in prefixes)
        {
            if (prompt.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
            {
                var term = prompt[prefix.Length..].Trim();

                return string.IsNullOrWhiteSpace(term)
                    ? null
                    : term;
            }
        }

        return null;
    }

    private static bool IsSearchCommand(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        string[] prefixes =
        [
            "search:",
            "search ",
            "raadi:",
            "raadi ",
            "ka raadi ",
            "find in database:"
        ];

        var text = content.TrimStart();

        return prefixes.Any(prefix =>
            text.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase));
    }

    private async Task<AiResponse> ExecuteWithRetryAsync(
        IAiProvider provider,
        AiRequest request,
        CancellationToken cancellationToken)
    {
        const int maxAttempts = 3;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                Console.WriteLine(
                    $"Attempt {attempt}/{maxAttempts}: {provider.ProviderName}");

                string answer = await provider.GenerateResponseAsync(
                    request,
                    cancellationToken);

                stopwatch.Stop();

                return new AiResponse
                {
                    ProviderName = provider.ProviderName,
                    ModelName = provider.ModelName,
                    Content = answer,
                    IsSuccessful = true,
                    Duration = stopwatch.Elapsed
                };
            }
            catch (OperationCanceledException)
            {
                stopwatch.Stop();
                throw;
            }
            catch (HttpRequestException ex)
                when (IsTemporaryError(ex) && attempt < maxAttempts)
            {
                stopwatch.Stop();

                int delaySeconds = (int)Math.Pow(2, attempt);

                Console.WriteLine(
                    $"Temporary error. Retrying in {delaySeconds} seconds...");

                await Task.Delay(
                    TimeSpan.FromSeconds(delaySeconds),
                    cancellationToken);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                return new AiResponse
                {
                    ProviderName = provider.ProviderName,
                    ModelName = provider.ModelName,
                    IsSuccessful = false,
                    ErrorMessage = ex.Message,
                    Duration = stopwatch.Elapsed
                };
            }
        }

        return new AiResponse
        {
            ProviderName = provider.ProviderName,
            ModelName = provider.ModelName,
            IsSuccessful = false,
            ErrorMessage =
                $"{provider.ProviderName} failed after {maxAttempts} attempts."
        };
    }

    private static bool IsTemporaryError(
        HttpRequestException exception)
    {
        return exception.StatusCode is
            HttpStatusCode.TooManyRequests or
            HttpStatusCode.ServiceUnavailable or
            HttpStatusCode.BadGateway or
            HttpStatusCode.GatewayTimeout;
    }
}
