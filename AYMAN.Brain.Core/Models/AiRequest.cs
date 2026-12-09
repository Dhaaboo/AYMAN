using AYMAN.Brain.Core.Conversations;

namespace AYMAN.Brain.Core.Models;

public class AiRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;

    public string? SystemPrompt { get; set; }

    public string? Model { get; set; }

    public float Temperature { get; set; } = 0.7f;

    public int MaxTokens { get; set; } = 2048;

    public List<AiMessage> Messages { get; set; } = [];
}