using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Infrastructure.Persistence;
using Pharmacy.Infrastructure.Persistence.Repositories;
using Pharmacy.Infrastructure.Reminders;
using Pharmacy.Infrastructure.Security;
using Pharmacy.Infrastructure.Storage;
using Pharmacy.Infrastructure.Time;

namespace Pharmacy.Infrastructure;

/// <summary>
/// Registers the infrastructure: EF Core against SQL Server (or the in-memory provider for the
/// smoke test), the repositories behind the application's interfaces, JWT issuing and password hashing.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        var provider = configuration["Database:Provider"] ?? DatabaseProviders.SqlServer;

        if (string.Equals(provider, DatabaseProviders.InMemory, StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<PharmacyDbContext>(options => options.UseInMemoryDatabase("PharmacyManagement"));
        }
        else
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? throw new InvalidOperationException(
                    "Connection string 'Default' is missing. Set ConnectionStrings:Default (or ConnectionStrings__Default).");

            services.AddDbContext<PharmacyDbContext>(options =>
                options.UseSqlServer(connectionString, sql =>
                {
                    sql.MigrationsAssembly(typeof(PharmacyDbContext).Assembly.FullName);

                    // A dropped connection in the middle of a sale should be retried, not surfaced
                    // to the pharmacist as a failed invoice.
                    sql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
                }));
        }

        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<IInventoryAlertRepository, InventoryAlertRepository>();
        services.AddScoped<IInventoryStockRepository, InventoryStockRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IReferenceDataRepository, ReferenceDataRepository>();
        services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<ISalesRepository, SalesRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerCreditRepository, CustomerCreditRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IReturnRepository, ReturnRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IHerbRepository, HerbRepository>();
        services.AddScoped<IMedicationPlanRepository, MedicationPlanRepository>();
        services.AddScoped<ITradeInRepository, TradeInRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.Configure<WhatsAppBridgeSettings>(configuration.GetSection(WhatsAppBridgeSettings.SectionName));
        services.AddHttpClient<IFinancialReportSharer, WhatsAppBridgeReportSharer>((provider, client) =>
        {
            var settings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<WhatsAppBridgeSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddHttpClient<IMedicationReminderSender, WhatsAppBridgeReminderSender>((provider, client) =>
        {
            var settings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<WhatsAppBridgeSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(20);
        });

        services.Configure<FileStorageSettings>(configuration.GetSection(FileStorageSettings.SectionName));
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
