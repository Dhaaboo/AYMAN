
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Storage.Data;
using Microsoft.EntityFrameworkCore;

namespace AYMAN.Brain.Storage.Services;

public sealed class DatabaseQueryService : IDatabaseQueryService
{
    private readonly AymanDbContext _context;

    public DatabaseQueryService(AymanDbContext context)
    {
        _context = context;
    }

    // =========================================
    // DATABASE STATISTICS
    // =========================================

    public async Task<int> GetConversationCountAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        return await _context.Conversations
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId.Trim(),
                cancellationToken);
    }

    public async Task<int> GetMessageCountAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        return await (
            from message in _context.ConversationMessages.AsNoTracking()
            join conversation in _context.Conversations.AsNoTracking()
                on message.ConversationId equals conversation.Id
            where conversation.UserId == userId.Trim()
            select message.Id
        ).CountAsync(cancellationToken);
    }

    public async Task<int> GetMemoryCountAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        return await _context.Memories
            .AsNoTracking()
            .CountAsync(
                x => x.UserId == userId.Trim(),
                cancellationToken);
    }

    // =========================================
    // SEARCH CONVERSATIONS
    // =========================================

    public async Task<IReadOnlyList<string>> SearchConversationsAsync(
        string userId,
        string searchTerm,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateSearchTerm(searchTerm);

        var normalizedUserId = userId.Trim();
        var term = searchTerm.Trim();

        return await _context.Conversations
            .AsNoTracking()
            .Where(x =>
                x.UserId == normalizedUserId &&
                x.Title.Contains(term))
            .OrderByDescending(x => x.UpdatedAt)
            .Take(20)
            .Select(x =>
                $"ID: {x.Id} | " +
                $"Title: {x.Title} | " +
                $"Updated: {x.UpdatedAt}")
            .ToListAsync(cancellationToken);
    }

    // =========================================
    // SEARCH MESSAGES
    // =========================================

    public async Task<IReadOnlyList<string>> SearchMessagesAsync(
        string userId,
        string searchTerm,
        int limit = 20,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateSearchTerm(searchTerm);

        if (limit < 1 || limit > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(limit),
                "Limit waa inuu u dhexeeyaa 1 iyo 100.");
        }

        var normalizedUserId = userId.Trim();
        var term = searchTerm.Trim();

        // SQL Server wuxuu shaandhaynayaa xogta marka hore.
        var query =
            from message in _context.ConversationMessages.AsNoTracking()
            join conversation in _context.Conversations.AsNoTracking()
                on message.ConversationId equals conversation.Id
            where conversation.UserId == normalizedUserId
                  && message.Content.Contains(term)
                  && message.Role != "system"
                  && !message.Content.StartsWith("Database search:")
                  && !message.Content.StartsWith("search:")
                  && !message.Content.StartsWith("raadi:")
            orderby message.CreatedAt descending
            select new
            {
                ConversationId = conversation.Id,
                conversation.Title,
                message.Role,
                message.Content,
                message.CreatedAt
            };

        // Soo qaado natiijooyin dheeraad ah si filters-ka ugu dambeeya
        // ay u helaan fursad ay ku reebaan jawaabihii hore.
        var messages = await query
            .Take(limit * 3)
            .ToListAsync(cancellationToken);

        return messages
            .Where(x => !IsSearchCommand(x.Content))
            .Where(x => !IsPreviousSearchResponse(x.Role, x.Content))
            .Where(x => !IsDatabaseSearchRecord(x.Content))
            .Take(limit)
            .Select(x =>
                $"Conversation ID: {x.ConversationId} | " +
                $"Title: {x.Title} | " +
                $"Role: {x.Role} | " +
                $"Message: {CreateExcerpt(x.Content)} | " +
                $"Date: {x.CreatedAt:yyyy-MM-dd HH:mm:ss}")
            .ToList();
    }

    // =========================================
    // SEARCH FILTERS
    // =========================================

    private static bool IsSearchCommand(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        var text = content.TrimStart();

        string[] prefixes =
        [
            "search:",
            "search ",
            "raadi:",
            "raadi ",
            "ka raadi ",
            "find in database:",
            "Database search:"
        ];

        return prefixes.Any(prefix =>
            text.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsPreviousSearchResponse(
        string role,
        string content)
    {
        if (!role.Equals(
                "assistant",
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(content))
            return false;

        string[] markers =
        [
            "Natiijooyinka raadinta",
            "DATABASE SEARCH RESULTS",
            "DATABASE SEARCH:",
            "falanqaynta natiijooyinka dhabta ah ee ka soo baxay raadinta"
        ];

        return markers.Any(marker =>
            content.Contains(
                marker,
                StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsDatabaseSearchRecord(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return false;

        return content.TrimStart().StartsWith(
            "Database search:",
            StringComparison.OrdinalIgnoreCase);
    }

    private static string CreateExcerpt(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return string.Empty;

        const int maxLength = 500;

        var text = content.Trim();

        if (text.Length <= maxLength)
            return text;

        return text[..maxLength] + "...";
    }

    // =========================================
    // VALIDATION
    // =========================================

    private static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "User ID madhan ma noqon karo.",
                nameof(userId));
        }

        if (userId.Trim().Length > 100)
        {
            throw new ArgumentException(
                "User ID kama badnaan karo 100 characters.",
                nameof(userId));
        }
    }

    private static void ValidateSearchTerm(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException(
                "Search term madhan ma noqon karo.",
                nameof(searchTerm));
        }

        if (searchTerm.Trim().Length > 200)
        {
            throw new ArgumentException(
                "Search term kama badnaan karo 200 characters.",
                nameof(searchTerm));
        }
    }
}
