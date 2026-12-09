using AYMAN.Brain.Core.Interfaces;
using AYMAN.Brain.Storage.Data;
using AYMAN.Brain.Storage.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AYMAN.Brain.Storage.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddAymanStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("AymanDatabase")
            ?? throw new InvalidOperationException(
                "AymanDatabase connection string lama helin.");

        services.AddDbContext<AymanDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IAiMemoryService, AiMemoryService>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IDatabaseQueryService, DatabaseQueryService>();

        return services;
    }
}