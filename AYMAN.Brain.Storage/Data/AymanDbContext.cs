
using AYMAN.Brain.Core.Models.Conversations;
using AYMAN.Brain.Storage.Entities;
using Microsoft.EntityFrameworkCore;

namespace AYMAN.Brain.Storage.Data;

public class AymanDbContext : DbContext
{
    public AymanDbContext(
        DbContextOptions<AymanDbContext> options)
        : base(options)
    {
    }

    public DbSet<AiMemory> Memories => Set<AiMemory>();

    public DbSet<Conversation> Conversations =>
        Set<Conversation>();

    public DbSet<ConversationMessage> ConversationMessages =>
        Set<ConversationMessage>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // AI Memory Configuration
        modelBuilder.Entity<AiMemory>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.MemoryKey)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.MemoryValue)
                .HasMaxLength(4000)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.UserId,
                x.MemoryKey
            }).IsUnique();
        });

        // Conversation Configuration
        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Title)
                .HasMaxLength(300)
                .IsRequired();

            entity.HasMany(x => x.Messages)
                .WithOne(x => x.Conversation)
                .HasForeignKey(x => x.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Conversation Message Configuration
        modelBuilder.Entity<ConversationMessage>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Role)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(x => x.Content)
                .IsRequired();

            entity.HasIndex(x => new
            {
                x.ConversationId,
                x.CreatedAt
            });
        });
    }
}
