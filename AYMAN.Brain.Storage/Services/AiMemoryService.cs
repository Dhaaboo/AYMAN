
using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Core.Models;
using AYMAN.Brain.Storage.Data;
using AYMAN.Brain.Storage.Entities;
using Microsoft.EntityFrameworkCore;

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

        if (string.IsNullOrWhiteSpace(memoryValue))
            throw new ArgumentException(
                "Memory value madhan ma noqon karo.",
                nameof(memoryValue));

        memoryKey = memoryKey.Trim();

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
                MemoryValue = memoryValue.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            };

            await _context.Memories.AddAsync(
                memory,
                cancellationToken);
        }
        else
        {
            memory.MemoryValue = memoryValue.Trim();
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

        return await _context.Memories
            .AsNoTracking()
            .Where(x => x.UserId == userId &&
                        x.MemoryKey == memoryKey.Trim())
            .Select(x => x.MemoryValue)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AiMemoryInfo>> GetAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        return await _context.Memories
            .AsNoTracking()
            .Where(x => x.UserId == userId)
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

        var memory = await _context.Memories.FirstOrDefaultAsync(
            x => x.UserId == userId &&
                 x.MemoryKey == memoryKey.Trim(),
            cancellationToken);

        if (memory is null)
            return;

        _context.Memories.Remove(memory);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User ID madhan ma noqon karo.",
                nameof(userId));

        if (userId.Length > 450)
            throw new ArgumentException(
                "User ID wuxuu ka badan yahay 450 characters.",
                nameof(userId));
    }

    private static void ValidateMemoryKey(string memoryKey)
    {
        if (string.IsNullOrWhiteSpace(memoryKey))
            throw new ArgumentException(
                "Memory key madhan ma noqon karo.",
                nameof(memoryKey));

        if (memoryKey.Trim().Length > 200)
            throw new ArgumentException(
                "Memory key wuxuu ka badan yahay 200 characters.",
                nameof(memoryKey));
    }
}
