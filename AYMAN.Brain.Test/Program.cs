
using AYMAN.Brain.Core.Conversations;
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using AYMAN.Brain.Core.Services;
using AYMAN.Brain.Providers.Extensions;
using AYMAN.Brain.Storage.Extensions;
using AYMAN.Brain.Storage.Factories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

const string userId = "default-user";

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<AymanDbContextFactory>()
    .AddEnvironmentVariables()
    .Build();

var services = new ServiceCollection();

services.AddSingleton<IConfiguration>(configuration);
services.AddAymanProviders(configuration);
services.AddAymanStorage(configuration);

using var serviceProvider = services.BuildServiceProvider();

var brain = serviceProvider.GetRequiredService<AiBrainService>();
var modelSelector = serviceProvider.GetRequiredService<AiModelSelector>();
var memoryService = serviceProvider.GetRequiredService<IAiMemoryService>();
var conversationService = serviceProvider.GetRequiredService<IConversationService>();
var databaseService = serviceProvider.GetRequiredService<IDatabaseQueryService>();

Console.WriteLine("==================================");
Console.WriteLine("          AYMAN AI BRAIN");
Console.WriteLine("==================================");

var availableModels = modelSelector.GetAvailableModels();

if (availableModels.Count == 0)
{
    Console.WriteLine("No AI providers are available.");
    return;
}

Console.WriteLine("\nAVAILABLE AI PROVIDERS");

for (var i = 0; i < availableModels.Count; i++)
{
    var model = availableModels[i];

    Console.WriteLine(
        $"{i + 1}. {model.ProviderName} | {model.ModelName} | Available: {model.IsAvailable}");
}

Console.Write("\nSelect provider number: ");

if (!int.TryParse(Console.ReadLine(), out var providerChoice) ||
    providerChoice < 1 ||
    providerChoice > availableModels.Count)
{
    Console.WriteLine("Invalid provider selection.");
    return;
}

var selectedModel = availableModels[providerChoice - 1];

if (!selectedModel.IsAvailable)
{
    Console.WriteLine("Selected provider is unavailable.");
    return;
}

Console.WriteLine($"\nSelected: {selectedModel.ProviderName}");

var exitApplication = false;

while (!exitApplication)
{
    Console.WriteLine("\n==================================");
    Console.WriteLine("          CONVERSATION MENU");
    Console.WriteLine("==================================");
    Console.WriteLine("1. New conversation");
    Console.WriteLine("2. Continue conversation");
    Console.WriteLine("3. Rename conversation");
    Console.WriteLine("4. Delete conversation");
    Console.WriteLine("5. Database statistics");
    Console.WriteLine("6. Exit AYMAN");
    Console.WriteLine("==================================");

    Console.Write("\nSelect option: ");
    var menuChoice = Console.ReadLine()?.Trim();

    try
    {
        switch (menuChoice)
        {
            case "1":
                await StartNewConversationAsync();
                break;

            case "2":
                await ContinueConversationAsync();
                break;

            case "3":
                await RenameConversationAsync();
                break;

            case "4":
                await DeleteConversationAsync();
                break;

            case "5":
                await ShowDatabaseStatisticsAsync();
                break;

            case "6":
            case "exit":
            case "quit":
                exitApplication = true;
                Console.WriteLine("AYMAN stopped.");
                break;

            default:
                Console.WriteLine("Invalid menu option.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nAYMAN Error: {ex.Message}");
    }
}

async Task StartNewConversationAsync()
{
    Console.Write("\nConversation title: ");
    var title = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(title))
        title = "New Conversation";

    var conversation = await conversationService.CreateConversationAsync(
        userId,
        title);

    Console.WriteLine($"\nConversation created. ID: {conversation.Id}");

    await RunChatAsync(conversation.Id);
}

async Task ContinueConversationAsync()
{
    var conversations =
        await conversationService.GetUserConversationsAsync(userId);

    if (conversations.Count == 0)
    {
        Console.WriteLine("No conversations found.");
        return;
    }

    Console.WriteLine("\nYOUR CONVERSATIONS");

    foreach (var conversation in conversations)
    {
        Console.WriteLine(
            $"{conversation.Id}. {conversation.Title} | Updated: {conversation.UpdatedAt:g}");
    }

    Console.Write("\nEnter conversation ID: ");

    if (!int.TryParse(Console.ReadLine(), out var conversationId))
    {
        Console.WriteLine("Invalid conversation ID.");
        return;
    }

    var selectedConversation =
        await conversationService.GetConversationAsync(userId, conversationId);

    if (selectedConversation is null)
    {
        Console.WriteLine("Conversation not found.");
        return;
    }

    await RunChatAsync(conversationId);
}

async Task RenameConversationAsync()
{
    Console.Write("\nConversation ID: ");

    if (!int.TryParse(Console.ReadLine(), out var conversationId))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Console.Write("New title: ");
    var newTitle = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(newTitle))
    {
        Console.WriteLine("Title cannot be empty.");
        return;
    }

    await conversationService.RenameConversationAsync(
        userId,
        conversationId,
        newTitle);

    Console.WriteLine("Conversation renamed.");
}

async Task DeleteConversationAsync()
{
    Console.Write("\nConversation ID: ");

    if (!int.TryParse(Console.ReadLine(), out var conversationId))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Console.Write("Confirm deletion? (y/n): ");

    if (!string.Equals(
        Console.ReadLine()?.Trim(),
        "y",
        StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Deletion cancelled.");
        return;
    }

    await conversationService.DeleteConversationAsync(
        userId,
        conversationId);

    Console.WriteLine("Conversation deleted.");
}

async Task ShowDatabaseStatisticsAsync()
{
    var conversationCount =
        await databaseService.GetConversationCountAsync(userId);

    var messageCount =
        await databaseService.GetMessageCountAsync(userId);

    var memoryCount =
        await databaseService.GetMemoryCountAsync(userId);

    Console.WriteLine("\n========== AYMAN DATABASE ==========");
    Console.WriteLine($"Conversations: {conversationCount}");
    Console.WriteLine($"Messages:      {messageCount}");
    Console.WriteLine($"Memories:      {memoryCount}");
    Console.WriteLine("====================================");
}

async Task RunChatAsync(int conversationId)
{
    var conversation =
        await conversationService.GetConversationAsync(userId, conversationId);

    if (conversation is null)
    {
        Console.WriteLine("Conversation not found.");
        return;
    }

    var chatHistory = conversation.Messages
        .OrderBy(x => x.CreatedAt)
        .Select(message => new AiMessage
        {
            Role = message.Role,
            Content = message.Content
        })
        .ToList();

    var memories = await memoryService.GetAllAsync(userId);

    var systemPrompt = """
    You are AYMAN, an intelligent AI assistant.

    Language rules:
    - Respond in Somali first.
    - Use English when requested or when technical terms require it.
    - Give clear and practical answers.

    Database rules:
    - Use only database information supplied in the current request.
    - Never claim to have queried the database unless query results are supplied.
    - Never invent database records or statistics.
    """;

    if (memories.Count > 0)
    {
        systemPrompt += "\n\nUSER MEMORIES:\n";

        foreach (var memory in memories)
        {
            systemPrompt +=
                $"- {memory.MemoryKey}: {memory.MemoryValue}\n";
        }
    }

    Console.WriteLine($"\nAYMAN CHAT: {conversation.Title}");
    Console.WriteLine("Commands:");
    Console.WriteLine("exit or /exit        = Return to menu");
    Console.WriteLine("quit or /quit        = Close AYMAN");
    Console.WriteLine("db                   = Database statistics");
    Console.WriteLine("search: term         = Search database using Gemini");
    Console.WriteLine("Remember: key=value  = Save memory");
    Console.WriteLine("------------------------------------");

    while (true)
    {
        Console.Write("\nYou: ");

        var input = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input))
            continue;

        if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
            input.Equals("/exit", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nChat session ended.");
            return;
        }

        if (input.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
            input.Equals("/quit", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nAYMAN stopped.");
            Environment.Exit(0);
            return;
        }

        if (input.Equals("db", StringComparison.OrdinalIgnoreCase))
        {
            await ShowDatabaseStatisticsAsync();
            continue;
        }

        if (TryGetSearchTerm(input, out var searchTerm))
        {
            await SearchDatabaseWithGeminiAsync(
                searchTerm,
                conversationId,
                chatHistory);

            continue;
        }

        if (input.StartsWith(
            "Remember:",
            StringComparison.OrdinalIgnoreCase))
        {
            var memoryText = input["Remember:".Length..].Trim();
            var separatorIndex = memoryText.IndexOf('=');

            if (separatorIndex <= 0)
            {
                Console.WriteLine("Use: Remember: key=value");
                continue;
            }

            var key = memoryText[..separatorIndex].Trim();
            var value = memoryText[(separatorIndex + 1)..].Trim();

            if (string.IsNullOrWhiteSpace(key) ||
                string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Memory key and value are required.");
                continue;
            }

            await memoryService.SaveAsync(userId, key, value);

            Console.WriteLine("Memory saved.");
            continue;
        }

        await SendNormalMessageAsync(
            input,
            conversationId,
            systemPrompt,
            chatHistory);
    }
}

async Task SearchDatabaseWithGeminiAsync(
    string searchTerm,
    int conversationId,
    List<AiMessage> chatHistory)
{
    try
    {
        Console.WriteLine("\nSearching SQL Server...");

        var conversationResults =
            await databaseService.SearchConversationsAsync(
                userId,
                searchTerm);

        var messageResults =
            await databaseService.SearchMessagesAsync(
                userId,
                searchTerm);

        var databaseContext = new StringBuilder();

        databaseContext.AppendLine("REAL DATABASE SEARCH RESULTS");
        databaseContext.AppendLine($"Search term: {searchTerm}");
        databaseContext.AppendLine();

        databaseContext.AppendLine("CONVERSATIONS:");

        if (conversationResults.Count == 0)
            databaseContext.AppendLine("No matching conversations.");

        foreach (var result in conversationResults)
            databaseContext.AppendLine($"- {result}");

        databaseContext.AppendLine();
        databaseContext.AppendLine("MESSAGES:");

        if (messageResults.Count == 0)
            databaseContext.AppendLine("No matching messages.");

        foreach (var result in messageResults)
            databaseContext.AppendLine($"- {result}");

        var searchPrompt = $"""
        The user searched the AYMAN database for: {searchTerm}

        Analyze the database results supplied in the system prompt.

        Instructions:
        - Respond in Somali.
        - Summarize matching conversations and messages.
        - State clearly when no matching results exist.
        - Do not invent records, messages, dates, or statistics.
        - Use only the supplied database results.
        - If the results do not answer the question, say so.
        """;

        // Dedicated search prompt.
        // No previous chat history or user memories are included.
        var searchSystemPrompt = """
        You are AYMAN's database search analysis assistant.

        Your task is to explain actual SQL Server search results.

        Strict rules:
        - Use only the database results supplied below.
        - Do not use previous conversations or outside assumptions.
        - Do not invent database records, messages, dates, or statistics.
        - Clearly state when no matching results exist.
        - Respond in Somali.
        """;

        var request = new AiRequest
        {
            UserId = userId,
            Prompt = searchPrompt,
            SystemPrompt = searchSystemPrompt +
                "\n\n" +
                databaseContext +
                "\n\nUse only these database results.",
            Temperature = 0.2f,
            MaxTokens = 2048,

            // Important: isolate this request from previous chat history.
            Messages = []
        };

        Console.WriteLine("Sending isolated search results to Gemini...");

        var response = await brain.GenerateAsync(
            request,
            "Gemini");

        if (!response.IsSuccessful)
        {
            Console.WriteLine(
                $"\nGemini Error: {response.ErrorMessage}");
            return;
        }

        Console.WriteLine($"\nAYMAN: {response.Content}");

        Console.WriteLine(
            $"[{response.ProviderName} | {response.ModelName} | {response.Duration}]");

        await conversationService.AddMessageAsync(
            userId,
            conversationId,
            "user",
            $"Database search: {searchTerm}");

        await conversationService.AddMessageAsync(
            userId,
            conversationId,
            "assistant",
            response.Content);

        chatHistory.Add(new AiMessage
        {
            Role = "user",
            Content = $"Database search: {searchTerm}"
        });

        chatHistory.Add(new AiMessage
        {
            Role = "assistant",
            Content = response.Content
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nDatabase/Gemini error: {ex.Message}");
    }
}

async Task SendNormalMessageAsync(
    string input,
    int conversationId,
    string systemPrompt,
    List<AiMessage> chatHistory)
{
    await conversationService.AddMessageAsync(
        userId,
        conversationId,
        "user",
        input);

    chatHistory.Add(new AiMessage
    {
        Role = "user",
        Content = input
    });

    var request = new AiRequest
    {
        UserId = userId,
        Prompt = input,
        SystemPrompt = systemPrompt,
        Temperature = 0.7f,
        MaxTokens = 2048,
        Messages = chatHistory
    };

    try
    {
        var response = await brain.GenerateAsync(
            request,
            selectedModel.ProviderName);

        if (!response.IsSuccessful)
        {
            Console.WriteLine(
                $"\nAYMAN Error: {response.ErrorMessage}");
            return;
        }

        Console.WriteLine($"\nAYMAN: {response.Content}");

        Console.WriteLine(
            $"[{response.ProviderName} | {response.ModelName} | {response.Duration}]");

        await conversationService.AddMessageAsync(
            userId,
            conversationId,
            "assistant",
            response.Content);

        chatHistory.Add(new AiMessage
        {
            Role = "assistant",
            Content = response.Content
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nAYMAN Error: {ex.Message}");
    }
}

static bool TryGetSearchTerm(string input, out string searchTerm)
{
    string[] prefixes =
    [
        "search:",
        "search ",
        "raadi:",
        "raadi ",
        "ka raadi "
    ];

    foreach (var prefix in prefixes)
    {
        if (input.StartsWith(
            prefix,
            StringComparison.OrdinalIgnoreCase))
        {
            searchTerm = input[prefix.Length..].Trim();
            return !string.IsNullOrWhiteSpace(searchTerm);
        }
    }

    searchTerm = string.Empty;
    return false;
}
