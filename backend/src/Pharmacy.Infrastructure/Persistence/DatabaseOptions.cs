namespace Pharmacy.Infrastructure.Persistence;

/// <summary>Which database provider the API runs on.</summary>
public static class DatabaseProviders
{
    /// <summary>SQL Server: the real database for development and production.</summary>
    public const string SqlServer = "SqlServer";

    /// <summary>EF Core in-memory provider, used only for the local smoke test where no SQL Server is available.</summary>
    public const string InMemory = "InMemory";
}
