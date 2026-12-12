using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Pharmacy.Infrastructure.Persistence;

/// <summary>
/// Brings the database up to date on startup: applies migrations on SQL Server, creates the model
/// on the in-memory provider. Never drops anything.
/// </summary>
public static class DatabaseInitializer
{
    public static async Task InitialiseAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseInitializer));
        var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();

        var provider = configuration["Database:Provider"] ?? DatabaseProviders.SqlServer;

        if (string.Equals(provider, DatabaseProviders.InMemory, StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("Creating the in-memory database model.");
            await db.Database.EnsureCreatedAsync(cancellationToken);
            return;
        }

        var pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();

        if (pending.Count > 0)
        {
            logger.LogInformation("Applying {Count} pending migration(s): {Migrations}", pending.Count, string.Join(", ", pending));
        }

        await db.Database.MigrateAsync(cancellationToken);
    }
}
