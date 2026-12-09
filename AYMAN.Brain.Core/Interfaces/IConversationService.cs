using AYMAN.Brain.Core.Models.Conversations;

namespace AYMAN.Brain.Core.Interfaces;

public interface IConversationService
{
    Task<Conversation> CreateConversationAsync(
        string userId,
        string title,
        CancellationToken cancellationToken = default);

    Task AddMessageAsync(
        string userId,
        int conversationId,
        string role,
        string content,
        CancellationToken cancellationToken = default);

    Task<Conversation?> GetConversationAsync(
        string userId,
        int conversationId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Conversation>> GetUserConversationsAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task RenameConversationAsync(
        string userId,
        int conversationId,
        string newTitle,
        CancellationToken cancellationToken = default);

    Task DeleteConversationAsync(
        string userId,
        int conversationId,
        CancellationToken cancellationToken = default);
}