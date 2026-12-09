using AYMAN.Brain.Storage.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AYMAN.Brain.Storage.Factories;

public sealed class AymanDbContextFactory
    : IDesignTimeDbContextFactory<AymanDbContext>
{
    public AymanDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<AymanDbContextFactory>()
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("AymanDatabase")
            ?? throw new InvalidOperationException(
                "AymanDatabase connection string lama helin.");

        var options = new DbContextOptionsBuilder<AymanDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AymanDbContext(options);
    }
}