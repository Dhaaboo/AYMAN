
namespace AYMAN.Brain.Core.Models;

public class AiResponse
{
    public string ProviderName { get; set; } = string.Empty;

    public string ModelName { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsSuccessful { get; set; }

    public string? ErrorMessage { get; set; }

    public TimeSpan Duration { get; set; }
}
