using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Pharmacy.Infrastructure.Persistence;

/// <summary>
/// Used by `dotnet ef` when generating migrations. Migrations are always generated for SQL Server,
/// whatever provider the API itself is running on, so the migration files match the real database.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PharmacyDbContext>
{
    public PharmacyDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=PharmacyManagementDb;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<PharmacyDbContext>()
            .UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(PharmacyDbContext).Assembly.FullName))
            .Options;

        return new PharmacyDbContext(options);
    }
}
