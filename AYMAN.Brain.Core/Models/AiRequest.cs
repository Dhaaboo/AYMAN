
namespace AYMAN.Brain.Core.Models;

public class AiRequest
{
    public string Prompt { get; set; } = string.Empty;

    public string? SystemPrompt { get; set; }

    public string? Model { get; set; }

    public float Temperature { get; set; } = 0.7f;

    public int MaxTokens { get; set; } = 2048;
}
