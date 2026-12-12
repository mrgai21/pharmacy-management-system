using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence;

/// <summary>
/// Development seed data: one branch, a few companies and active ingredients, the permission list,
/// the four roles' users, a handful of items with stock batches, and one patient with a medication
/// plan. Runs only when the tables are empty, so it never overwrites real data.
/// Passwords come from configuration ("Seed:...Password"), which is set in appsettings.Development.json
/// for local work only.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseSeeder));
        var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var clock = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        if (await db.AppUsers.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Seed data already present; nothing to do.");
            return;
        }

        logger.LogInformation("Seeding development data.");

        var branch = new Branch
        {
            Name = "الفرع الرئيسي",
            Address = "شارع الهرم، الجيزة",
            Phone = "0233334444",
            IsActive = true
        };

        var secondBranch = new Branch
        {
            Name = "فرع الدقي",
            Address = "شارع التحرير، الدقي، الجيزة",
            Phone = "0233335555",
            IsActive = true
        };

        db.Branches.AddRange(branch, secondBranch);

        var companies = new[]
        {
            new Company { Name = "إيبيكو" },
            new Company { Name = "نوفارتس" },
            new Company { Name = "سيديكو" },
            new Company { Name = "ممفيس" }
        };

        db.Companies.AddRange(companies);

        var ingredients = new[]
        {
            new ActiveIngredient { Name = "Paracetamol" },
            new ActiveIngredient { Name = "Ibuprofen" },
            new ActiveIngredient { Name = "Amoxicillin" },
            new ActiveIngredient { Name = "Metformin" },
            new ActiveIngredient { Name = "Omeprazole" },
            new ActiveIngredient { Name = "Vitamin C" }
        };

        db.ActiveIngredients.AddRange(ingredients);

        var permissions = new (string Key, string Name)[]
        {
            ("items.read", "عرض الأصناف"),
            ("items.create", "إضافة صنف"),
            ("items.update", "تعديل صنف"),
            ("inventory.read", "عرض المخزون"),
            ("inventory.adjust", "تسوية المخزون"),
            ("sales.create", "إتمام عملية بيع"),
            ("sales.return", "مرتجع بيع"),
            ("purchases.create", "إنشاء فاتورة مشتريات"),
            ("customers.manage", "إدارة العملاء"),
            ("reports.view", "عرض التقارير"),
            ("users.manage", "إدارة المستخدمين"),
            ("settings.manage", "إدارة الإعدادات"),
            ("audit.view", "عرض سجل النشاط")
        };

        var permissionEntities = permissions
            .Select(p => new Permission { Key = p.Key, Name = p.Name })
            .ToList();

        db.Permissions.AddRange(permissionEntities);

        var employees = new[]
        {
            new Employee { FullName = "محمد رمضان", JobTitle = "مدير النظام", Phone = "01000000001", HireDate = clock.UtcNow.AddYears(-2), Branch = branch },
            new Employee { FullName = "سارة أحمد", JobTitle = "صيدلي", Phone = "01000000002", HireDate = clock.UtcNow.AddYears(-1), Branch = branch },
            new Employee { FullName = "أحمد سمير", JobTitle = "كاشير", Phone = "01000000003", HireDate = clock.UtcNow.AddMonths(-6), Branch = branch },
            new Employee { FullName = "منى حسن", JobTitle = "مشرف", Phone = "01000000004", HireDate = clock.UtcNow.AddMonths(-3), Branch = secondBranch }
        };

        db.Employees.AddRange(employees);

        var users = new[]
        {
            NewUser("admin", hasher.Hash(configuration["Seed:AdminPassword"] ?? "Admin@12345"), UserRole.Administrator, employees[0], 100m, permissionEntities),
            NewUser("pharmacist", hasher.Hash(configuration["Seed:PharmacistPassword"] ?? "Pharmacist@123"), UserRole.Pharmacist, employees[1], 10m, permissionEntities.Where(p => p.Key is "items.read" or "items.create" or "items.update" or "inventory.read" or "inventory.adjust" or "sales.create" or "customers.manage")),
            NewUser("cashier", hasher.Hash(configuration["Seed:CashierPassword"] ?? "Cashier@123"), UserRole.Cashier, employees[2], 5m, permissionEntities.Where(p => p.Key is "items.read" or "sales.create")),
            NewUser("supervisor", hasher.Hash(configuration["Seed:SupervisorPassword"] ?? "Supervisor@123"), UserRole.Supervisor, employees[3], 25m, permissionEntities.Where(p => p.Key is "items.read" or "inventory.read" or "inventory.adjust" or "reports.view" or "audit.view"))
        };

        db.AppUsers.AddRange(users);

        var suppliers = new[]
        {
            new Supplier { Code = "SUP-0001", Name = "شركة النيل للأدوية", Phone1 = "0225556666", Address = "المعادي، القاهرة", BranchCode = "CAI-01" },
            new Supplier { Code = "SUP-0002", Name = "مخازن الشفاء", Phone1 = "0225557777", Address = "6 أكتوبر، الجيزة", BranchCode = "OCT-01" }
        };

        db.Suppliers.AddRange(suppliers);

        var items = new[]
        {
            NewItem("ITM-000001", "باراسيتامول 500 مجم أقراص", "Paracetamol 500mg Tablets", "6221001001001", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 20, 10, companies[0], ingredients[0]),
            NewItem("ITM-000002", "بروفين 400 مجم أقراص", "Brufen 400mg Tablets", "6221001001002", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Box, ItemUnit.Strip, ItemUnit.Tablet, 10, 10, companies[1], ingredients[1]),
            NewItem("ITM-000003", "أموكسيل 500 مجم كبسول", "Amoxil 500mg Capsules", "6221001001003", ItemCategory.MedicinesSolidForms, ItemSubCategory.Capsules, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Box, ItemUnit.Strip, ItemUnit.Capsule, 12, 10, companies[1], ingredients[2], requiresPrescription: true, minStockLevel: 30),
            NewItem("ITM-000004", "جلوكوفاج 850 مجم أقراص", "Glucophage 850mg Tablets", "6221001001004", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Box, ItemUnit.Strip, ItemUnit.Tablet, 10, 15, companies[1], ingredients[3], requiresPrescription: true),
            NewItem("ITM-000005", "لوزيك 20 مجم كبسول", "Losec 20mg Capsules", "6221001001005", ItemCategory.MedicinesSolidForms, ItemSubCategory.Capsules, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Box, ItemUnit.Strip, ItemUnit.Capsule, 10, 14, companies[1], ingredients[4], requiresPrescription: true, minStockLevel: 20),
            NewItem("ITM-000006", "فيتامين سي 500 مجم أقراص فوارة", "Vitamin C 500mg Effervescent", "6221001001006", ItemCategory.FoodSupplementsAndNutrition, ItemSubCategory.EffervescentTablets, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Box, ItemUnit.Tube, ItemUnit.Tablet, 12, 20, companies[0], ingredients[5]),
            NewItem("ITM-000007", "كريم مرطب للبشرة الجافة", "Moisturising Cream Dry Skin", "6221001001007", ItemCategory.SkinAndBodyCare, ItemSubCategory.Cream, UsageMethod.Topical, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tube, 24, 1, companies[2], null),
            NewItem("ITM-000008", "جهاز قياس ضغط الدم الرقمي", "Digital Blood Pressure Monitor", "6221001001008", ItemCategory.MedicalDevicesAndMeasuringTools, ItemSubCategory.BloodPressureMonitor, UsageMethod.Other, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Unit, 6, 1, companies[3], null)
        };

        db.Items.AddRange(items);

        await db.SaveChangesAsync(cancellationToken);

        var today = clock.UtcNow.Date;

        // Two completed purchase invoices, so every stock batch carries the purchase line and the
        // selling price it came from. The point of sale prices a line from the newest purchase line.
        var purchaseA = new PurchaseInvoice
        {
            Supplier = suppliers[0],
            User = users[0],
            Branch = branch,
            InvoiceDate = today.AddDays(-45),
            SupplierInvoiceNo = "S-1042",
            Status = PurchaseInvoiceStatus.Completed,
            Notes = "فاتورة افتتاحية"
        };

        var purchaseB = new PurchaseInvoice
        {
            Supplier = suppliers[1],
            User = users[0],
            Branch = branch,
            InvoiceDate = today.AddDays(-20),
            SupplierInvoiceNo = "S-2210",
            Status = PurchaseInvoiceStatus.Completed
        };

        var stockPlan = new (Item Item, PurchaseInvoice Invoice, Branch Branch, string Batch, DateTime Exp, decimal Quantity, decimal Cost, decimal Sell)[]
        {
            (items[0], purchaseA, branch, "B-2401", today.AddMonths(8), 400, 1.25m, 1.75m),
            (items[0], purchaseB, branch, "B-2402", today.AddMonths(18), 600, 1.30m, 1.75m),
            (items[1], purchaseB, branch, "B-2403", today.AddMonths(5), 150, 2.10m, 3.00m),
            (items[1], purchaseA, branch, "B-2312", today.AddMonths(-2), 40, 2.10m, 3.00m),
            (items[2], purchaseA, branch, "B-2404", today.AddMonths(11), 240, 3.40m, 5.50m),
            (items[3], purchaseB, branch, "B-2405", today.AddMonths(14), 300, 1.90m, 3.00m),
            (items[4], purchaseB, branch, "B-2406", today.AddMonths(3), 90, 4.75m, 7.50m),
            (items[5], purchaseA, branch, "B-2407", today.AddMonths(20), 120, 2.60m, 4.00m),
            (items[6], purchaseB, branch, "B-2408", today.AddMonths(24), 36, 18.00m, 28.00m),
            (items[7], purchaseB, secondBranch, "B-2409", today.AddYears(3), 8, 320.00m, 450.00m)
        };

        var stocks = new List<InventoryStock>();

        foreach (var plan in stockPlan)
        {
            var purchaseLine = new PurchaseInvoiceItem
            {
                Item = plan.Item,
                UnitUsed = plan.Item.MinUnit,
                Quantity = plan.Quantity,
                CostUnit = plan.Cost,
                SellPrice = plan.Sell,
                TotalCost = plan.Quantity * plan.Cost,
                Batch = plan.Batch,
                ExpDate = plan.Exp
            };

            plan.Invoice.Items.Add(purchaseLine);

            stocks.Add(new InventoryStock
            {
                Item = plan.Item,
                Branch = plan.Branch,
                PurchaseInvoiceItem = purchaseLine,
                Batch = plan.Batch,
                ExpDate = plan.Exp,
                Quantity = plan.Quantity,
                CostPerBaseUnit = plan.Cost
            });
        }

        foreach (var invoice in new[] { purchaseA, purchaseB })
        {
            invoice.SubTotal = invoice.Items.Sum(line => line.TotalCost);
            invoice.TotalCost = invoice.SubTotal;
        }

        db.PurchaseInvoices.AddRange(purchaseA, purchaseB);
        db.InventoryStocks.AddRange(stocks);

        db.Settings.Add(new Setting { Key = "pharmacy.name", Value = "صيدلية النور" });

        var customer = new Customer
        {
            Code = "CUS-0001",
            FullName = "فاطمة عبد الرحمن",
            Phone = "01122334455",
            Address = "فيصل، الجيزة",
            IsActive = true
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);

        db.CustomerConditions.Add(new CustomerCondition
        {
            CustomerId = customer.Id,
            ChronicCondition = ChronicCondition.Diabetes,
            DiagnosedDate = today.AddYears(-4),
            Notes = "متابعة دورية كل ثلاثة أشهر",
            IsActive = true
        });

        db.MedicationPlans.Add(new MedicationPlan
        {
            CustomerId = customer.Id,
            ItemId = items[3].Id,
            UserId = users[1].Id,
            Date = today,
            StartDate = today,
            EndDate = today.AddMonths(3),
            FirstDoseTime = new TimeSpan(9, 0, 0),
            DosesPerDay = 2,
            IntervalHours = 12,
            DoseAmount = 1,
            DoseUnit = DoseUnit.Tablet,
            Notes = "بعد الأكل",
            IsActive = true
        });

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seed complete: {Users} users, {Items} items, {Stocks} stock batches.", users.Length, items.Length, stocks.Count);
    }

    private static AppUser NewUser(
        string userName,
        string passwordHash,
        UserRole role,
        Employee employee,
        decimal maxDiscountPercent,
        IEnumerable<Permission> permissions) => new()
        {
            UserName = userName,
            PasswordHash = passwordHash,
            Role = role,
            Employee = employee,
            MaxDiscountPercent = maxDiscountPercent,
            IsActive = true,
            Permissions = permissions.Select(p => new UserPermission { Permission = p }).ToList()
        };

    private static Item NewItem(
        string code,
        string nameAr,
        string nameEn,
        string barcode,
        ItemCategory category,
        ItemSubCategory subCategory,
        UsageMethod usageMethod,
        ItemOrigin origin,
        ItemUnit maxUnit,
        ItemUnit midUnit,
        ItemUnit minUnit,
        int maxToMid,
        int midToMin,
        Company company,
        ActiveIngredient? ingredient,
        bool requiresPrescription = false,
        int minStockLevel = 10)
    {
        var item = new Item
        {
            Code = code,
            NameAr = nameAr,
            NameEn = nameEn,
            Barcode = barcode,
            Category = category,
            SubCategory = subCategory,
            UsageMethod = usageMethod,
            Origin = origin,
            MaxUnit = maxUnit,
            MidUnit = midUnit,
            MinUnit = minUnit,
            MaxToMidAmount = maxToMid,
            MidToMinAmount = midToMin,
            Company = company,
            RequiresPrescription = requiresPrescription,
            MinStockLevel = minStockLevel
        };

        if (ingredient is not null)
        {
            item.ActiveIngredients.Add(new ItemActiveIngredient { ActiveIngredient = ingredient });
        }

        return item;
    }
}
