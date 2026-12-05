
//using AYMAN.Brain.Core.Models;
//using AYMAN.Brain.Core.Services;
//using AYMAN.Brain.Providers.Extensions;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;

//var configuration = new ConfigurationBuilder()
//    .AddUserSecrets<Program>()
//    .Build();

//var services = new ServiceCollection();

//services.AddSingleton<IConfiguration>(configuration);

//services.AddAymanProviders(configuration);

//var serviceProvider = services.BuildServiceProvider();

//var brain = serviceProvider.GetRequiredService<AiBrainService>();
//var registry = serviceProvider.GetRequiredService<AiProviderRegistry>();

//Console.WriteLine("==================================");
//Console.WriteLine("          AYMAN AI BRAIN");
//Console.WriteLine("==================================");

//Console.WriteLine();
//Console.WriteLine("REGISTERED AI PROVIDERS");
//Console.WriteLine("----------------------------------");

//var providers = registry.GetProviders();

//foreach (var provider in providers)
//{
//    Console.WriteLine($"Provider : {provider.ProviderName}");
//    Console.WriteLine($"Model    : {provider.ModelName}");
//    Console.WriteLine($"Available: {provider.IsAvailable}");
//    Console.WriteLine("----------------------------------");
//}

//Console.WriteLine();
//Console.WriteLine("AI CHAT TEST");
//Console.WriteLine("----------------------------------");

//var request = new AiRequest
//{
//    SystemPrompt =
//        "You are AYMAN, an intelligent AI assistant. " +
//        "Respond in clear and natural Somali.",

//    Prompt = "Salaan AYMAN. Is bar oo sharax waxa aad qaban karto.",

//    Temperature = 0.7f,
//    MaxTokens = 1024
//};

//var response = await brain.GenerateAsync(
//    request,
//    "NVIDIA Nemotron Bolt");

//if (response.IsSuccessful)
//{
//    Console.WriteLine($"Provider : {response.ProviderName}");
//    Console.WriteLine($"Model    : {response.ModelName}");
//    Console.WriteLine($"Response : {response.Content}");
//    Console.WriteLine(
//        $"Duration : {response.Duration.TotalSeconds:F2} seconds");
//}
//else
//{
//    Console.WriteLine($"ERROR: {response.ErrorMessage}");
//}

//Console.WriteLine();
//Console.WriteLine("==================================");
//Console.WriteLine("       AYMAN TEST COMPLETED");
//Console.WriteLine("==================================");




using AYMAN.Brain.Core.Models;
using AYMAN.Brain.Core.Services;
using AYMAN.Brain.Providers.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var services = new ServiceCollection();

services.AddSingleton<IConfiguration>(configuration);
services.AddAymanProviders(configuration);

var serviceProvider = services.BuildServiceProvider();

var brain = serviceProvider.GetRequiredService<AiBrainService>();
var modelSelector = serviceProvider.GetRequiredService<AiModelSelector>();

Console.WriteLine("==================================");
Console.WriteLine("          AYMAN AI BRAIN");
Console.WriteLine("==================================");

var models = modelSelector.GetAvailableModels();

Console.WriteLine();
Console.WriteLine("SELECT AI PROVIDER");
Console.WriteLine("----------------------------------");

for (int i = 0; i < models.Count; i++)
{
    Console.WriteLine(
        $"{i + 1}. {models[i].ProviderName} | {models[i].ModelName}");
}

Console.WriteLine("----------------------------------");
Console.Write("Enter provider number: ");

var input = Console.ReadLine();

if (!int.TryParse(input, out int selection) ||
    selection < 1 ||
    selection > models.Count)
{
    Console.WriteLine("Invalid selection.");
    return;
}

var selectedModel = models[selection - 1];

Console.WriteLine();
Console.WriteLine($"Selected: {selectedModel.ProviderName}");
Console.WriteLine($"Model: {selectedModel.ModelName}");

Console.WriteLine();
Console.Write("Enter your prompt: ");

var prompt = Console.ReadLine();

if (string.IsNullOrWhiteSpace(prompt))
{
    Console.WriteLine("Prompt cannot be empty.");
    return;
}

var request = new AiRequest
{
    SystemPrompt =
        "You are AYMAN, an intelligent AI assistant. " +
        "Respond in clear and natural Somali.",

    Prompt = prompt,
    Temperature = 0.7f,
    MaxTokens = 2048
};

Console.WriteLine();
Console.WriteLine("AYMAN is processing your request...");
Console.WriteLine("----------------------------------");

var response = await brain.GenerateAsync(
    request,
    selectedModel.ProviderName);

if (response.IsSuccessful)
{
    Console.WriteLine($"Provider: {response.ProviderName}");
    Console.WriteLine($"Model: {response.ModelName}");
    Console.WriteLine();
    Console.WriteLine("AYMAN RESPONSE:");
    Console.WriteLine(response.Content);
    Console.WriteLine();
    Console.WriteLine(
        $"Duration: {response.Duration.TotalSeconds:F2} seconds");
}
else
{
    Console.WriteLine($"ERROR: {response.ErrorMessage}");
}

Console.WriteLine("----------------------------------");
Console.WriteLine("AYMAN AI BRAIN COMPLETED");



