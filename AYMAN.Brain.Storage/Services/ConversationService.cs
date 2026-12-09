
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models.Conversations;
using AYMAN.Brain.Storage.Data;
using Microsoft.EntityFrameworkCore;

namespace AYMAN.Brain.Storage.Services;

public sealed class ConversationService : IConversationService
{
    private readonly AymanDbContext _context;

    public ConversationService(AymanDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation> CreateConversationAsync(
        string userId,
        string title,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        title = string.IsNullOrWhiteSpace(title)
            ? "New Conversation"
            : title.Trim();

        ValidateTitle(title);

        var now = DateTime.UtcNow;

        var conversation = new Conversation
        {
            UserId = userId.Trim(),
            Title = title,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Conversations.Add(conversation);

        await _context.SaveChangesAsync(cancellationToken);

        return conversation;
    }

    public async Task AddMessageAsync(
        string userId,
        int conversationId,
        string role,
        string content,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateConversationId(conversationId);
        ValidateRole(role);

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException(
                "Message content madhan ma noqon karo.",
                nameof(content));

        var conversation = await FindUserConversationAsync(
            userId,
            conversationId,
            cancellationToken);

        if (conversation is null)
            throw new KeyNotFoundException(
                "Conversation lama helin.");

        var now = DateTime.UtcNow;

        var message = new ConversationMessage
        {
            ConversationId = conversationId,
            Role = role.Trim(),
            Content = content.Trim(),
            CreatedAt = now
        };

        _context.ConversationMessages.Add(message);

        conversation.UpdatedAt = now;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Conversation?> GetConversationAsync(
        string userId,
        int conversationId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateConversationId(conversationId);

        var conversation = await _context.Conversations
            .AsNoTracking()
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(
                x => x.Id == conversationId &&
                     x.UserId == userId.Trim(),
                cancellationToken);

        if (conversation is not null)
        {
            conversation.Messages = conversation.Messages
                .OrderBy(x => x.CreatedAt)
                .ToList();
        }

        return conversation;
    }

    public async Task<IReadOnlyList<Conversation>>
        GetUserConversationsAsync(
            string userId,
            CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        return await _context.Conversations
            .AsNoTracking()
            .Where(x => x.UserId == userId.Trim())
            .OrderByDescending(x => x.UpdatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task RenameConversationAsync(
        string userId,
        int conversationId,
        string newTitle,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateConversationId(conversationId);

        if (string.IsNullOrWhiteSpace(newTitle))
            throw new ArgumentException(
                "Conversation title madhan ma noqon karo.",
                nameof(newTitle));

        newTitle = newTitle.Trim();
        ValidateTitle(newTitle);

        var conversation = await FindUserConversationAsync(
            userId,
            conversationId,
            cancellationToken);

        if (conversation is null)
            throw new KeyNotFoundException(
                "Conversation lama helin.");

        conversation.Title = newTitle;
        conversation.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteConversationAsync(
        string userId,
        int conversationId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateConversationId(conversationId);

        var conversation = await FindUserConversationAsync(
            userId,
            conversationId,
            cancellationToken);

        if (conversation is null)
            return;

        _context.Conversations.Remove(conversation);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Conversation?> FindUserConversationAsync(
        string userId,
        int conversationId,
        CancellationToken cancellationToken)
    {
        return await _context.Conversations
            .FirstOrDefaultAsync(
                x => x.Id == conversationId &&
                     x.UserId == userId.Trim(),
                cancellationToken);
    }

    private static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User ID madhan ma noqon karo.",
                nameof(userId));

        if (userId.Trim().Length > 100)
            throw new ArgumentException(
                "User ID kama badnaan karo 100 characters.",
                nameof(userId));
    }

    private static void ValidateConversationId(int conversationId)
    {
        if (conversationId <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(conversationId),
                "Conversation ID waa inuu ka weyn yahay eber.");
    }

    private static void ValidateTitle(string title)
    {
        if (title.Length > 300)
            throw new ArgumentException(
                "Title kama badnaan karo 300 characters.",
                nameof(title));
    }

    private static void ValidateRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException(
                "Message role madhan ma noqon karo.",
                nameof(role));

        if (role.Trim().Length > 50)
            throw new ArgumentException(
                "Role kama badnaan karo 50 characters.",
                nameof(role));
    }
}
