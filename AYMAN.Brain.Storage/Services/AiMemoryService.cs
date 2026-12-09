using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using AYMAN.Brain.Storage.Data;
using AYMAN.Brain.Storage.Entities;
using Microsoft.EntityFrameworkCore;
using static AYMAN.Brain.Storage.Validation.InputValidator;

namespace AYMAN.Brain.Storage.Services;

public class AiMemoryService : IAiMemoryService
{
    private readonly AymanDbContext _context;

    public AiMemoryService(AymanDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(
        string userId,
        string memoryKey,
        string memoryValue,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateMemoryKey(memoryKey);
        ValidateMemoryValue(memoryValue);

        userId = userId.Trim();
        memoryKey = memoryKey.Trim();
        memoryValue = memoryValue.Trim();

        var memory = await _context.Memories.FirstOrDefaultAsync(
            x => x.UserId == userId &&
                 x.MemoryKey == memoryKey,
            cancellationToken);

        var now = DateTime.UtcNow;

        if (memory is null)
        {
            memory = new AiMemory
            {
                UserId = userId,
                MemoryKey = memoryKey,
                MemoryValue = memoryValue,
                CreatedAt = now,
                UpdatedAt = now
            };

            await _context.Memories.AddAsync(
                memory,
                cancellationToken);
        }
        else
        {
            memory.MemoryValue = memoryValue;
            memory.UpdatedAt = now;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<string?> GetAsync(
        string userId,
        string memoryKey,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateMemoryKey(memoryKey);

        var normalizedUserId = userId.Trim();
        var normalizedKey = memoryKey.Trim();

        return await _context.Memories
            .AsNoTracking()
            .Where(x => x.UserId == normalizedUserId &&
                        x.MemoryKey == normalizedKey)
            .Select(x => x.MemoryValue)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AiMemoryInfo>> GetAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        var normalizedUserId = userId.Trim();

        return await _context.Memories
            .AsNoTracking()
            .Where(x => x.UserId == normalizedUserId)
            .OrderBy(x => x.MemoryKey)
            .Select(x => new AiMemoryInfo
            {
                MemoryKey = x.MemoryKey,
                MemoryValue = x.MemoryValue,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        string userId,
        string memoryKey,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);
        ValidateMemoryKey(memoryKey);

        var normalizedUserId = userId.Trim();
        var normalizedKey = memoryKey.Trim();

        var memory = await _context.Memories.FirstOrDefaultAsync(
            x => x.UserId == normalizedUserId &&
                 x.MemoryKey == normalizedKey,
            cancellationToken);

        if (memory is null)
            return;

        _context.Memories.Remove(memory);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateMemoryKey(string memoryKey)
    {
        if (string.IsNullOrWhiteSpace(memoryKey))
            throw new ArgumentException(
                "Memory key madhan ma noqon karo.",
                nameof(memoryKey));

        if (memoryKey.Trim().Length > MaxMemoryKeyLength)
            throw new ArgumentException(
                $"Memory key kama badnaan karo {MaxMemoryKeyLength} characters.",
                nameof(memoryKey));
    }

    private static void ValidateMemoryValue(string memoryValue)
    {
        if (string.IsNullOrWhiteSpace(memoryValue))
            throw new ArgumentException(
                "Memory value madhan ma noqon karo.",
                nameof(memoryValue));

        if (memoryValue.Trim().Length > MaxMemoryValueLength)
            throw new ArgumentException(
                $"Memory value kama badnaan karo {MaxMemoryValueLength} characters.",
                nameof(memoryValue));
    }
}
