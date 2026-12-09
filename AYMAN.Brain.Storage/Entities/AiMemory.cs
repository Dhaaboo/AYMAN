
using System.ComponentModel.DataAnnotations;

namespace AYMAN.Brain.Storage.Entities;

public class AiMemory
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string UserId { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string MemoryKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string MemoryValue { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
