
namespace AYMAN.Brain.Core.Interfaces;

public interface IDatabaseQueryService
{
    Task<int> GetConversationCountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> GetMessageCountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> GetMemoryCountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> SearchConversationsAsync(
        string userId,
        string searchTerm,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> SearchMessagesAsync(
        string userId,
        string searchTerm,
        int limit = 20,
        CancellationToken cancellationToken = default);
}
