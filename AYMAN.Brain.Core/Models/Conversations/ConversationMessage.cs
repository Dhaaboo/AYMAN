
using System.ComponentModel.DataAnnotations;

namespace AYMAN.Brain.Core.Models.Conversations;

public class ConversationMessage
{
    public int Id { get; set; }

    public int ConversationId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Conversation Conversation { get; set; } = null!;
}
