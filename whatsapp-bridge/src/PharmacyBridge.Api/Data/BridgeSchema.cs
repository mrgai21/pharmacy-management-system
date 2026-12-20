using Microsoft.EntityFrameworkCore;

namespace PharmacyBridge.Data;

/// <summary>
/// The bridge keeps its data in one SQLite file created from the model. A file made by an older build
/// has no report tables, and EnsureCreated does not add tables to a database that already exists, so
/// the additions are applied here with plain IF NOT EXISTS statements. Running them on a fresh file is
/// a no-op.
/// </summary>
public static class BridgeSchema
{
    public static async Task EnsureAsync(BridgeDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.EnsureCreatedAsync(cancellationToken);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "ReportSnapshots" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_ReportSnapshots" PRIMARY KEY AUTOINCREMENT,
                "PublicId" TEXT NOT NULL,
                "BranchName" TEXT NULL,
                "GeneratedAtUtc" TEXT NOT NULL,
                "PeriodFrom" TEXT NOT NULL,
                "PeriodTo" TEXT NOT NULL,
                "SalesTotal" TEXT NOT NULL,
                "SalesCount" INTEGER NOT NULL,
                "PurchasesTotal" TEXT NOT NULL,
                "SupplierOwed" TEXT NOT NULL,
                "PayloadJson" TEXT NOT NULL,
                "ReceivedAtUtc" TEXT NOT NULL
            );
            """, cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """CREATE UNIQUE INDEX IF NOT EXISTS "IX_ReportSnapshots_PublicId" ON "ReportSnapshots" ("PublicId");""",
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """CREATE INDEX IF NOT EXISTS "IX_ReportSnapshots_GeneratedAtUtc" ON "ReportSnapshots" ("GeneratedAtUtc");""",
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "OwnerAccounts" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_OwnerAccounts" PRIMARY KEY AUTOINCREMENT,
                "UserName" TEXT NOT NULL,
                "PasswordHash" TEXT NOT NULL,
                "CreatedAtUtc" TEXT NOT NULL,
                "LastLoginAtUtc" TEXT NULL
            );
            """, cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """CREATE UNIQUE INDEX IF NOT EXISTS "IX_OwnerAccounts_UserName" ON "OwnerAccounts" ("UserName");""",
            cancellationToken);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "OwnerSessions" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_OwnerSessions" PRIMARY KEY AUTOINCREMENT,
                "TokenHash" TEXT NOT NULL,
                "CreatedAtUtc" TEXT NOT NULL,
                "ExpiresAtUtc" TEXT NOT NULL,
                "RevokedAtUtc" TEXT NULL
            );
            """, cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """CREATE UNIQUE INDEX IF NOT EXISTS "IX_OwnerSessions_TokenHash" ON "OwnerSessions" ("TokenHash");""",
            cancellationToken);
    }
}
