using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence;

/// <summary>
/// The pharmacy database. One DbSet per table of the team's ERD (thirty tables); column names and
/// table names are declared on the entities and in the configuration classes next to this file.
/// </summary>
public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<ActiveIngredient> ActiveIngredients => Set<ActiveIngredient>();
    public DbSet<ItemActiveIngredient> ItemActiveIngredients => Set<ItemActiveIngredient>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();
    public DbSet<SupplierPayment> SupplierPayments => Set<SupplierPayment>();
    public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems => Set<PurchaseInvoiceItem>();
    public DbSet<InventoryAlert> InventoryAlerts => Set<InventoryAlert>();
    public DbSet<InventoryAlertRead> InventoryAlertReads => Set<InventoryAlertRead>();
    public DbSet<StockAdjustment> StockAdjustments => Set<StockAdjustment>();
    public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();
    public DbSet<SalesInvoiceItemStock> SalesInvoiceItemStocks => Set<SalesInvoiceItemStock>();
    public DbSet<SalesInvoiceItem> SalesInvoiceItems => Set<SalesInvoiceItem>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerCreditEntry> CustomerCreditEntries => Set<CustomerCreditEntry>();
    public DbSet<SalesReturn> SalesReturns => Set<SalesReturn>();
    public DbSet<SalesReturnItem> SalesReturnItems => Set<SalesReturnItem>();
    public DbSet<GeneralReturn> GeneralReturns => Set<GeneralReturn>();
    public DbSet<GeneralReturnItem> GeneralReturnItems => Set<GeneralReturnItem>();
    public DbSet<ShortageItem> ShortageItems => Set<ShortageItem>();
    public DbSet<CashDrawerTransaction> CashDrawerTransactions => Set<CashDrawerTransaction>();
    public DbSet<CustomerCondition> CustomerConditions => Set<CustomerCondition>();
    public DbSet<MedicationPlan> MedicationPlans => Set<MedicationPlan>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();
    public DbSet<Disease> Diseases => Set<Disease>();
    public DbSet<DiseaseMonograph> DiseaseMonographs => Set<DiseaseMonograph>();
    public DbSet<Monograph> Monographs => Set<Monograph>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<TradeIn> TradeIns => Set<TradeIn>();
    public DbSet<TradeInItem> TradeInItems => Set<TradeInItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PharmacyDbContext).Assembly);
    }
}
