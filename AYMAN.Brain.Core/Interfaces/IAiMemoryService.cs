
namespace AYMAN.Brain.Core.Interfaces;

public interface IAiMemoryService
{
    Task SaveAsync(
        string userId,
        string memoryKey,
        string memoryValue,
        CancellationToken cancellationToken = default);

    Task<string?> GetAsync(
        string userId,
        string memoryKey,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Models.AiMemoryInfo>> GetAllAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string userId,
        string memoryKey,
        CancellationToken cancellationToken = default);
}
