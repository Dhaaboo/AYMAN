
using System.ComponentModel.DataAnnotations;

namespace AYMAN.Brain.Core.Models.Conversations;

public class Conversation
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = "New Conversation";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ConversationMessage> Messages { get; set; }
        = new List<ConversationMessage>();
}
