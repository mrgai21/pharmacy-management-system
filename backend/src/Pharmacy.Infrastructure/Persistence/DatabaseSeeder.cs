using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Returns;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence;

/// <summary>
/// Development seed data, shaped so every screen has something to show: two branches, three suppliers,
/// twenty-four items with purchase batches (including one expiring soon and one already expired),
/// fourteen patients with chronic diseases, prescriptions, fourteen days of shifts and sales with their
/// stock allocations, and the cash-drawer movements that go with them.
/// Runs only when the user table is empty, so it never overwrites real data.
/// Passwords come from configuration ("Seed:...Password"), set in appsettings.Development.json for local work.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>Fixed seed so the same demo data comes out on every machine.</summary>
    private const int RandomSeed = 20261212;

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
        var random = new Random(RandomSeed);
        var today = clock.UtcNow.Date;

        // ---------------------------------------------------------------- branches, companies, ingredients

        var mainBranch = new Branch { Name = "الفرع الرئيسي", Address = "شارع الهرم، الجيزة", Phone = "0233334444", IsActive = true };
        var dokkiBranch = new Branch { Name = "فرع الدقي", Address = "شارع التحرير، الدقي، الجيزة", Phone = "0233335555", IsActive = true };
        var maadiBranch = new Branch { Name = "فرع المعادي", Address = "شارع 9، المعادي، القاهرة", Phone = "0233336666", IsActive = true };
        db.Branches.AddRange(mainBranch, dokkiBranch, maadiBranch);

        var companies = new[]
        {
            new Company { Name = "إيبيكو" },
            new Company { Name = "نوفارتس" },
            new Company { Name = "سيديكو" },
            new Company { Name = "ممفيس" },
            new Company { Name = "أمون" },
            new Company { Name = "مينا فارم" }
        };
        db.Companies.AddRange(companies);

        var ingredients = new[]
        {
            new ActiveIngredient { Name = "Paracetamol" },
            new ActiveIngredient { Name = "Ibuprofen" },
            new ActiveIngredient { Name = "Amoxicillin" },
            new ActiveIngredient { Name = "Metformin" },
            new ActiveIngredient { Name = "Omeprazole" },
            new ActiveIngredient { Name = "Vitamin C" },
            new ActiveIngredient { Name = "Amlodipine" },
            new ActiveIngredient { Name = "Atorvastatin" },
            new ActiveIngredient { Name = "Salbutamol" },
            new ActiveIngredient { Name = "Insulin Glargine" }
        };
        db.ActiveIngredients.AddRange(ingredients);

        // ---------------------------------------------------------------- permissions and users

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

        var permissionEntities = permissions.Select(p => new Permission { Key = p.Key, Name = p.Name }).ToList();
        db.Permissions.AddRange(permissionEntities);

        var employees = new[]
        {
            new Employee { FullName = "محمد رمضان", JobTitle = "مدير النظام", Phone = "01000000001", HireDate = today.AddYears(-2), Branch = mainBranch },
            new Employee { FullName = "سارة أحمد", JobTitle = "صيدلي", Phone = "01000000002", HireDate = today.AddYears(-1), Branch = mainBranch },
            new Employee { FullName = "أحمد سمير", JobTitle = "كاشير", Phone = "01000000003", HireDate = today.AddMonths(-6), Branch = mainBranch },
            new Employee { FullName = "منى حسن", JobTitle = "مشرف", Phone = "01000000004", HireDate = today.AddMonths(-3), Branch = dokkiBranch },
            new Employee { FullName = "كريم فؤاد", JobTitle = "صيدلي", Phone = "01000000005", HireDate = today.AddMonths(-9), Branch = dokkiBranch }
        };
        db.Employees.AddRange(employees);

        var users = new[]
        {
            NewUser("admin", hasher.Hash(configuration["Seed:AdminPassword"] ?? "Admin@12345"), UserRole.Administrator, employees[0], 100m, permissionEntities),
            NewUser("pharmacist", hasher.Hash(configuration["Seed:PharmacistPassword"] ?? "Pharmacist@123"), UserRole.Pharmacist, employees[1], 10m, permissionEntities.Where(p => p.Key is "items.read" or "items.create" or "items.update" or "inventory.read" or "inventory.adjust" or "purchases.create" or "sales.create" or "sales.return" or "customers.manage" or "reports.view")),
            NewUser("cashier", hasher.Hash(configuration["Seed:CashierPassword"] ?? "Cashier@123"), UserRole.Cashier, employees[2], 5m, permissionEntities.Where(p => p.Key is "items.read" or "sales.create" or "sales.return" or "customers.manage")),
            NewUser("supervisor", hasher.Hash(configuration["Seed:SupervisorPassword"] ?? "Supervisor@123"), UserRole.Supervisor, employees[3], 25m, permissionEntities.Where(p => p.Key is "items.read" or "inventory.read" or "inventory.adjust" or "reports.view" or "audit.view")),
            NewUser("pharmacist2", hasher.Hash(configuration["Seed:PharmacistPassword"] ?? "Pharmacist@123"), UserRole.Pharmacist, employees[4], 10m, permissionEntities.Where(p => p.Key is "items.read" or "inventory.read" or "sales.create" or "customers.manage"))
        };
        db.AppUsers.AddRange(users);

        var suppliers = new[]
        {
            new Supplier { Code = "SUP-0001", Name = "شركة النيل للأدوية", Phone1 = "0225556666", Address = "المعادي، القاهرة", BranchCode = "CAI-01" },
            new Supplier { Code = "SUP-0002", Name = "مخازن الشفاء", Phone1 = "0225557777", Address = "6 أكتوبر، الجيزة", BranchCode = "OCT-01" },
            new Supplier { Code = "SUP-0003", Name = "ابن سينا فارما", Phone1 = "0225558888", Address = "مدينة نصر، القاهرة", BranchCode = "CAI-02" }
        };
        db.Suppliers.AddRange(suppliers);

        // ---------------------------------------------------------------- items

        var itemSeeds = new[]
        {
            new ItemSeed("ITM-000001", "باراسيتامول 500 مجم أقراص", "Paracetamol 500mg Tablets", "6221001001001", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 20, 10, 0, 0, false, 20, 1.25m, 1.75m),
            new ItemSeed("ITM-000002", "بروفين 400 مجم أقراص", "Brufen 400mg Tablets", "6221001001002", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 12, 10, 1, 1, false, 30, 2.10m, 3.00m),
            new ItemSeed("ITM-000003", "أموكسيل 500 مجم كبسول", "Amoxil 500mg Capsules", "6221001001003", ItemCategory.MedicinesSolidForms, ItemSubCategory.Capsules, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Capsule, 24, 12, 1, 2, true, 30, 3.40m, 5.50m),
            new ItemSeed("ITM-000004", "جلوكوفاج 850 مجم أقراص", "Glucophage 850mg Tablets", "6221001001004", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 20, 15, 1, 3, true, 25, 1.90m, 3.00m),
            new ItemSeed("ITM-000005", "لوزيك 20 مجم كبسول", "Losec 20mg Capsules", "6221001001005", ItemCategory.MedicinesSolidForms, ItemSubCategory.Capsules, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Capsule, 20, 14, 1, 4, true, 20, 4.75m, 7.50m),
            new ItemSeed("ITM-000006", "فيتامين سي 500 مجم أقراص فوارة", "Vitamin C 500mg Effervescent", "6221001001006", ItemCategory.FoodSupplementsAndNutrition, ItemSubCategory.EffervescentTablets, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Tube, ItemUnit.Tablet, 12, 20, 0, 5, false, 15, 2.60m, 4.00m),
            new ItemSeed("ITM-000007", "كريم مرطب للبشرة الجافة", "Moisturising Cream Dry Skin", "6221001001007", ItemCategory.SkinAndBodyCare, ItemSubCategory.Cream, UsageMethod.Topical, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tube, 24, 1, 2, null, false, 6, 18.00m, 28.00m),
            new ItemSeed("ITM-000008", "جهاز قياس ضغط الدم الرقمي", "Digital Blood Pressure Monitor", "6221001001008", ItemCategory.MedicalDevicesAndMeasuringTools, ItemSubCategory.BloodPressureMonitor, UsageMethod.Other, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Unit, 6, 1, 3, null, false, 3, 320.00m, 450.00m),
            new ItemSeed("ITM-000009", "كونكور 5 مجم أقراص", "Concor 5mg Tablets", "6221001001009", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 20, 15, 1, 6, true, 20, 2.40m, 3.75m),
            new ItemSeed("ITM-000010", "أتورفاستاتين 20 مجم أقراص", "Atorvastatin 20mg Tablets", "6221001001010", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 20, 14, 1, 7, true, 15, 3.10m, 4.80m),
            new ItemSeed("ITM-000011", "فنتولين بخاخ 100 ميكروجرام", "Ventolin Inhaler 100mcg", "6221001001011", ItemCategory.MedicinesLiquidForms, ItemSubCategory.Spray, UsageMethod.OralInhalation, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Unit, 12, 1, 1, 8, true, 10, 22.00m, 32.00m),
            new ItemSeed("ITM-000012", "لانتوس سولوستار 100 وحدة/مل", "Lantus SoloStar 100IU/ml", "6221001001012", ItemCategory.MedicinesInjectables, ItemSubCategory.Injections, UsageMethod.Subcutaneous, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Syringe, 5, 5, 1, 9, true, 8, 145.00m, 185.00m),
            new ItemSeed("ITM-000013", "شراب تاسيتين 100 مل", "Tussin Syrup 100ml", "6221001001013", ItemCategory.MedicinesLiquidForms, ItemSubCategory.SyrupOrSuspension, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Bottle, 12, 1, 4, null, false, 12, 9.50m, 14.00m),
            new ItemSeed("ITM-000014", "قطرة عين توبيكس 5 مل", "Tobex Eye Drops 5ml", "6221001001014", ItemCategory.MedicinesLiquidForms, ItemSubCategory.Drops, UsageMethod.Ophthalmic, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Bottle, 24, 1, 5, null, true, 10, 7.20m, 11.00m),
            new ItemSeed("ITM-000015", "جل مضاد للبكتيريا 30 جم", "Antibacterial Gel 30g", "6221001001015", ItemCategory.SkinAndBodyCare, ItemSubCategory.Gel, UsageMethod.Topical, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tube, 24, 1, 2, null, false, 8, 11.00m, 17.50m),
            new ItemSeed("ITM-000016", "شامبو ضد القشرة 400 مل", "Anti-Dandruff Shampoo 400ml", "6221001001016", ItemCategory.HairCare, ItemSubCategory.Shampoo, UsageMethod.Topical, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Bottle, 12, 1, 5, null, false, 6, 26.00m, 39.00m),
            new ItemSeed("ITM-000017", "معجون أسنان بالفلورايد 100 مل", "Fluoride Toothpaste 100ml", "6221001001017", ItemCategory.OralAndDentalCare, ItemSubCategory.Soap, UsageMethod.Topical, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tube, 24, 1, 5, null, false, 10, 14.00m, 22.00m),
            new ItemSeed("ITM-000018", "كمامات طبية معقمة (50 قطعة)", "Sterile Medical Masks (50)", "6221001001018", ItemCategory.MedicalAndSurgicalSupplies, ItemSubCategory.SterileDevices, UsageMethod.Other, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 2, null, false, 12, 32.00m, 48.00m),
            new ItemSeed("ITM-000019", "شاش طبي 10 سم × 10 سم", "Sterile Gauze 10x10cm", "6221001001019", ItemCategory.MedicalAndSurgicalSupplies, ItemSubCategory.GauzeAndBandages, UsageMethod.Other, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 24, 1, 3, null, false, 10, 8.00m, 13.00m),
            new ItemSeed("ITM-000020", "حفاضات أطفال مقاس 3", "Baby Diapers Size 3", "6221001001020", ItemCategory.BabyAndMaternity, ItemSubCategory.BabyDiapers, UsageMethod.Other, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Pack, ItemUnit.Unit, 6, 30, 5, null, false, 40, 95.00m, 135.00m),
            new ItemSeed("ITM-000021", "حليب أطفال 400 جم", "Infant Formula 400g", "6221001001021", ItemCategory.BabyAndMaternity, ItemSubCategory.BabyFood, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 12, 1, 3, null, false, 8, 78.00m, 105.00m),
            new ItemSeed("ITM-000022", "أقراص جلوكوز لقياس السكر (50)", "Glucose Test Strips (50)", "6221001001022", ItemCategory.MedicalDevicesAndMeasuringTools, ItemSubCategory.GlucoseTestStrips, UsageMethod.Other, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 10, 1, 1, null, false, 6, 120.00m, 165.00m),
            new ItemSeed("ITM-000023", "بابونج مجفف 100 جم", "Dried Chamomile 100g", "6221001001023", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 4, null, false, 6, 12.00m, 19.00m),
            new ItemSeed("ITM-000024", "مضاد التهاب أموكسيكلاف 625 مجم", "Amoxiclav 625mg Tablets", "6221001001024", ItemCategory.MedicinesSolidForms, ItemSubCategory.Tablets, UsageMethod.Oral, ItemOrigin.Imported, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Tablet, 14, 14, 2, 2, true, 20, 4.20m, 6.50m),
            new ItemSeed("ITM-000025", "نعناع مجفف 100 جم", "Dried Peppermint 100g", "6221001001025", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 11.00m, 18.00m),
            new ItemSeed("ITM-000026", "يانسون مجفف 100 جم", "Dried Anise 100g", "6221001001026", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 10.00m, 16.00m),
            new ItemSeed("ITM-000027", "زنجبيل مجفف 100 جم", "Dried Ginger 100g", "6221001001027", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 14.00m, 22.00m),
            new ItemSeed("ITM-000028", "سنامكي (سنا) 100 جم", "Senna Leaves 100g", "6221001001028", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 9.00m, 15.00m),
            new ItemSeed("ITM-000029", "عرقسوس مجفف 100 جم", "Dried Liquorice 100g", "6221001001029", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 12.00m, 19.00m),
            new ItemSeed("ITM-000030", "زعتر مجفف 100 جم", "Dried Thyme 100g", "6221001001030", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 11.00m, 18.00m),
            new ItemSeed("ITM-000031", "كراوية مجففة 100 جم", "Dried Caraway 100g", "6221001001031", ItemCategory.Herbs, ItemSubCategory.DriedHerbs, UsageMethod.Oral, ItemOrigin.Local, ItemUnit.Carton, ItemUnit.Box, ItemUnit.Pack, 20, 1, 5, null, false, 6, 10.00m, 16.00m)
        };

        var items = itemSeeds.Select(seed => seed.ToEntity(companies, ingredients)).ToArray();
        db.Items.AddRange(items);
        await db.SaveChangesAsync(cancellationToken);

        // ---------------------------------------------------------------- purchases and their stock batches

        var purchaseSeeds = new[]
        {
            (Supplier: suppliers[0], Branch: mainBranch, DaysAgo: 60, No: "S-1042", Lines: new[] { 0, 1, 2, 3 }),
            (Supplier: suppliers[1], Branch: mainBranch, DaysAgo: 35, No: "S-2210", Lines: new[] { 4, 5, 6, 7, 8, 9 }),
            (Supplier: suppliers[2], Branch: mainBranch, DaysAgo: 14, No: "S-3301", Lines: new[] { 10, 11, 12, 13, 14, 15, 16, 17 }),
            (Supplier: suppliers[1], Branch: mainBranch, DaysAgo: 10, No: "S-3410", Lines: new[] { 22, 24, 25, 26, 27, 28, 29, 30 }),
            (Supplier: suppliers[0], Branch: dokkiBranch, DaysAgo: 21, No: "S-1188", Lines: new[] { 18, 19, 20, 21, 22, 23 })
        };

        var stocks = new List<InventoryStock>();
        var purchases = new List<PurchaseInvoice>();
        var batchCounter = 2400;

        foreach (var seed in purchaseSeeds)
        {
            var invoice = new PurchaseInvoice
            {
                Supplier = seed.Supplier,
                User = users[0],
                Branch = seed.Branch,
                InvoiceDate = today.AddDays(-seed.DaysAgo),
                SupplierInvoiceNo = seed.No,
                Status = PurchaseInvoiceStatus.Completed
            };

            foreach (var index in seed.Lines)
            {
                var item = items[index];
                var itemSeed = itemSeeds[index];

                // Two batches per line: one expiring within a few months, one further out.
                for (var batch = 0; batch < 2; batch++)
                {
                    batchCounter++;
                    // Aim each batch at a realistic shelf value rather than a fixed unit count, so an
                    // expensive device does not arrive as thousands of pieces.
                    var targetValue = batch == 0 ? 1200m : 2400m;
                    var quantity = Math.Max(10m, Math.Round(targetValue / itemSeed.Cost, 0));
                    var expiry = batch == 0 ? today.AddMonths(2 + random.Next(0, 4)) : today.AddMonths(14 + random.Next(0, 12));

                    var line = new PurchaseInvoiceItem
                    {
                        Item = item,
                        UnitUsed = item.MinUnit,
                        Quantity = quantity,
                        CostUnit = itemSeed.Cost,
                        SellPrice = itemSeed.Sell,
                        TotalCost = quantity * itemSeed.Cost,
                        Batch = $"B-{batchCounter}",
                        ExpDate = expiry
                    };

                    invoice.Items.Add(line);

                    stocks.Add(new InventoryStock
                    {
                        Item = item,
                        Branch = seed.Branch,
                        PurchaseInvoiceItem = line,
                        Batch = line.Batch,
                        ExpDate = expiry,
                        Quantity = quantity,
                        CostPerBaseUnit = itemSeed.Cost
                    });
                }
            }

            invoice.SubTotal = invoice.Items.Sum(line => line.TotalCost);
            invoice.TotalCost = invoice.SubTotal;
            purchases.Add(invoice);
        }

        // One batch that has already expired and one that runs out this month, so the expiry screen
        // has something to warn about.
        var expiredLine = new PurchaseInvoiceItem
        {
            Item = items[1],
            UnitUsed = items[1].MinUnit,
            Quantity = 120,
            CostUnit = 2.10m,
            SellPrice = 3.00m,
            TotalCost = 252m,
            Batch = "B-2312",
            ExpDate = today.AddDays(-25)
        };
        purchases[0].Items.Add(expiredLine);
        stocks.Add(new InventoryStock
        {
            Item = items[1],
            Branch = mainBranch,
            PurchaseInvoiceItem = expiredLine,
            Batch = expiredLine.Batch,
            ExpDate = expiredLine.ExpDate,
            Quantity = 120,
            CostPerBaseUnit = 2.10m
        });
        purchases[0].SubTotal += expiredLine.TotalCost;
        purchases[0].TotalCost = purchases[0].SubTotal;

        db.PurchaseInvoices.AddRange(purchases);
        db.InventoryStocks.AddRange(stocks);
        await db.SaveChangesAsync(cancellationToken);

        // ---------------------------------------------------------------- what was paid back to the suppliers
        // Two suppliers were paid most of what they are owed, the third only part of it, so the balances
        // screen shows a settled supplier, one still owed money and one paid ahead.
        var payments = new[]
        {
            new SupplierPayment { Supplier = suppliers[0], User = users[0], PaymentDate = today.AddDays(-40), Amount = purchases.Where(p => p.Supplier == suppliers[0]).Sum(p => p.TotalCost) * 0.6m, Method = SupplierPaymentMethod.BankTransfer, Reference = "TR-8891" },
            new SupplierPayment { Supplier = suppliers[0], User = users[0], PaymentDate = today.AddDays(-12), Amount = purchases.Where(p => p.Supplier == suppliers[0]).Sum(p => p.TotalCost) * 0.4m, Method = SupplierPaymentMethod.Cash, Notes = "سداد باقي رصيد الشهر" },
            new SupplierPayment { Supplier = suppliers[1], User = users[1], PaymentDate = today.AddDays(-20), Amount = purchases.Where(p => p.Supplier == suppliers[1]).Sum(p => p.TotalCost) * 0.35m, Method = SupplierPaymentMethod.Cheque, Reference = "CH-4471" },
            new SupplierPayment { Supplier = suppliers[2], User = users[0], PaymentDate = today.AddDays(-7), Amount = purchases.Where(p => p.Supplier == suppliers[2]).Sum(p => p.TotalCost) * 0.5m, Method = SupplierPaymentMethod.BankTransfer, Reference = "TR-9024" }
        };

        foreach (var payment in payments)
        {
            payment.Amount = Math.Round(payment.Amount, 2);
        }

        db.SupplierPayments.AddRange(payments);
        await db.SaveChangesAsync(cancellationToken);

        // ---------------------------------------------------------------- patients

        var customerSeeds = new (string Name, string Phone, string Address, ChronicDisease[] Diseases)[]
        {
            ("فاطمة عبد الرحمن", "01122334455", "فيصل، الجيزة", [ChronicDisease.Dm]),
            ("سيد إبراهيم محمد", "01122334456", "العمرانية، الجيزة", [ChronicDisease.Htn, ChronicDisease.Ihd]),
            ("نجاة السيد", "01122334457", "الدقي، الجيزة", [ChronicDisease.Dm, ChronicDisease.Htn]),
            ("مصطفى كامل", "01122334458", "الهرم، الجيزة", [ChronicDisease.CopdAsthma]),
            ("هدى فتحي", "01122334459", "المهندسين، الجيزة", [ChronicDisease.HypoHyperThyroidism]),
            ("عبد الله الشريف", "01122334460", "إمبابة، الجيزة", [ChronicDisease.Ckd, ChronicDisease.Htn]),
            ("أمينة حسن", "01122334461", "فيصل، الجيزة", [ChronicDisease.Chf, ChronicDisease.Af]),
            ("طارق زكي", "01122334462", "6 أكتوبر، الجيزة", [ChronicDisease.Dm]),
            ("سعاد محمود", "01122334463", "بولاق الدكرور، الجيزة", [ChronicDisease.OldCvs]),
            ("إبراهيم عادل", "01122334464", "المعادي، القاهرة", [ChronicDisease.Cld]),
            ("ليلى مرسي", "01122334465", "زهراء المعادي، القاهرة", [ChronicDisease.PostCovid, ChronicDisease.HypoHyperThyroidism]),
            ("حسن عليوة", "01122334466", "دار السلام، القاهرة", []),
            ("منال صابر", "01122334467", "الوراق، الجيزة", [ChronicDisease.Htn]),
            ("يوسف حمدي", "01122334468", "أوسيم، الجيزة", [ChronicDisease.Af, ChronicDisease.Ckd, ChronicDisease.Dm])
        };

        var customers = new List<Customer>();

        for (var i = 0; i < customerSeeds.Length; i++)
        {
            var seed = customerSeeds[i];

            var customer = new Customer
            {
                Code = $"CUS-{i + 1:D4}",
                FullName = seed.Name,
                Phone = seed.Phone,
                Address = seed.Address,
                IsActive = true
            };

            foreach (var disease in seed.Diseases)
            {
                customer.Conditions.Add(new CustomerCondition
                {
                    ChronicDisease = disease,
                    DiagnosedDate = today.AddYears(-1 - random.Next(0, 6)),
                    Notes = disease switch
                    {
                        ChronicDisease.Dm => "متابعة السكر التراكمي كل ثلاثة أشهر",
                        ChronicDisease.Htn => "قياس الضغط أسبوعياً",
                        ChronicDisease.CopdAsthma => "بخاخ عند اللزوم",
                        _ => null
                    },
                    IsActive = true
                });
            }

            customers.Add(customer);
        }

        db.Customers.AddRange(customers);
        await db.SaveChangesAsync(cancellationToken);

        // ---------------------------------------------------------------- shifts

        var cashier = users[2];
        var pharmacist = users[1];

        var shifts = new List<Shift>();

        foreach (var daysAgo in new[] { 13, 12, 11, 9, 8, 7, 6, 5, 4, 3, 2, 1 })
        {
            var opened = today.AddDays(-daysAgo).AddHours(9);
            var closed = opened.AddHours(11);
            shifts.Add(new Shift
            {
                OpenedBy = cashier.Id,
                OpenedAt = opened,
                OpeningCash = 300m,
                ClosedAt = closed,
                HandedOverTo = pharmacist.Id
            });
        }

        var todayShift = new Shift
        {
            OpenedBy = cashier.Id,
            OpenedAt = today.AddHours(9),
            OpeningCash = 300m
        };

        shifts.Add(todayShift);
        db.Shifts.AddRange(shifts);
        await db.SaveChangesAsync(cancellationToken);

        // ---------------------------------------------------------------- sales with their allocations

        var sellableStocks = stocks
            .Where(stock => stock.ExpDate > today && stock.Branch == mainBranch)
            .GroupBy(stock => stock.Item.Code)
            .ToDictionary(group => group.Key, group => group.OrderBy(stock => stock.ExpDate).ToList());

        var invoices = new List<SalesInvoice>();
        var drawerMovements = new List<CashDrawerTransaction>();
        var prescriptions = new List<Prescription>();

        foreach (var shift in shifts)
        {
            var day = shift.OpenedAt.Date;
            var salesToday = day == today ? 4 : random.Next(2, 6);
            var sequence = 0;

            for (var s = 0; s < salesToday; s++)
            {
                sequence++;
                var saleTime = shift.OpenedAt.AddMinutes(25 * sequence + random.Next(0, 20));
                var lineCount = random.Next(1, 4);
                var usedItems = new HashSet<string>();

                var invoice = new SalesInvoice
                {
                    InvoiceNo = $"INV-{day:yyyyMMdd}-{sequence:D4}",
                    InvoiceDate = saleTime,
                    PaymentType = random.Next(0, 10) switch
                    {
                        <= 5 => PaymentType.Cash,
                        <= 8 => PaymentType.Visa,
                        _ => PaymentType.Credit
                    },
                    Status = SalesInvoiceStatus.Completed,
                    ShiftId = shift.Id,
                    UserId = cashier.Id,
                    BranchId = mainBranch.Id
                };

                var gross = 0m;
                var discount = 0m;

                for (var l = 0; l < lineCount; l++)
                {
                    var itemSeed = itemSeeds[random.Next(0, itemSeeds.Length)];
                    var item = items.First(candidate => candidate.Code == itemSeed.Code);

                    if (!sellableStocks.TryGetValue(item.Code, out var batches) || batches.Count == 0 || !usedItems.Add(item.Code))
                    {
                        continue;
                    }

                    var available = batches.Sum(batch => batch.Quantity);

                    if (available < 1)
                    {
                        continue;
                    }

                    var quantity = Math.Min(available, random.Next(1, 4) * (itemSeed.MinUnit == ItemUnit.Tablet || itemSeed.MinUnit == ItemUnit.Capsule ? 10 : 1));
                    var remaining = quantity;
                    var line = new SalesInvoiceItem
                    {
                        ItemId = item.Id,
                        SelectedUnit = item.MinUnit,
                        Quantity = quantity,
                        UnitPrice = itemSeed.Sell,
                        Discount = 0m
                    };

                    foreach (var batch in batches)
                    {
                        if (remaining <= 0)
                        {
                            break;
                        }

                        var take = Math.Min(batch.Quantity, remaining);

                        if (take <= 0)
                        {
                            continue;
                        }

                        batch.Quantity -= take;
                        remaining -= take;
                        line.StockAllocations.Add(new SalesInvoiceItemStock
                        {
                            InventoryStockId = batch.Id,
                            DedicatedQuantity = take
                        });
                    }

                    if (remaining > 0)
                    {
                        continue;
                    }

                    if (item.RequiresPrescription)
                    {
                        var prescription = new Prescription
                        {
                            ItemId = item.Id,
                            CustomerId = customers[random.Next(0, customers.Count)].Id,
                            PrescriptionImagePath = $"seed/prescriptions/rx-{item.Id:D4}-{sequence:D4}.jpg",
                            DispensedByUserId = pharmacist.Id,
                            DispensedAt = saleTime,
                            Notes = "روشتة مصورة عند التسليم"
                        };

                        prescriptions.Add(prescription);
                        line.Prescription = prescription;
                    }

                    var lineGross = quantity * itemSeed.Sell;
                    var lineDiscount = random.Next(0, 6) == 0 ? Math.Round(lineGross * 0.05m, 2) : 0m;
                    line.Discount = lineDiscount;
                    line.Subtotal = lineGross - lineDiscount;
                    gross += lineGross;
                    discount += lineDiscount;

                    invoice.Items.Add(line);
                }

                if (invoice.Items.Count == 0)
                {
                    continue;
                }

                invoice.TotalAmount = gross - discount;

                if (invoice.PaymentType == PaymentType.Credit)
                {
                    invoice.CustomerId = customers[random.Next(0, customers.Count)].Id;
                }
                else if (random.Next(0, 2) == 0)
                {
                    invoice.CustomerId = customers[random.Next(0, customers.Count)].Id;
                }

                invoices.Add(invoice);

                if (invoice.PaymentType == PaymentType.Cash)
                {
                    drawerMovements.Add(new CashDrawerTransaction
                    {
                        ShiftId = shift.Id,
                        Type = CashDrawerTransactionType.Sale,
                        Amount = invoice.TotalAmount
                    });
                }
            }
        }

        // A few expenses taken out of the drawer, so the shift summary is not just sales.
        drawerMovements.Add(new CashDrawerTransaction { ShiftId = shifts[^1].Id, Type = CashDrawerTransactionType.Expense, Amount = 45m });
        drawerMovements.Add(new CashDrawerTransaction { ShiftId = shifts[^2].Id, Type = CashDrawerTransactionType.Expense, Amount = 60m });

        // Patient accounts (آجل): a credit invoice charges the patient's account, and every account that
        // owes something paid part of it back at the counter today, so the statements have both sides.
        var creditEntries = new List<CustomerCreditEntry>();
        var receiptSequence = 0;

        foreach (var invoice in invoices.Where(invoice => invoice.PaymentType == PaymentType.Credit && invoice.CustomerId is not null))
        {
            creditEntries.Add(new CustomerCreditEntry
            {
                CustomerId = invoice.CustomerId!.Value,
                EntryDate = invoice.InvoiceDate,
                Type = CustomerCreditEntryType.Invoice,
                Amount = invoice.TotalAmount,
                Reference = invoice.InvoiceNo,
                SalesInvoice = invoice,
                ShiftId = invoice.ShiftId,
                UserId = invoice.UserId,
                CreatedAt = invoice.InvoiceDate
            });
        }

        foreach (var account in creditEntries.GroupBy(entry => entry.CustomerId).ToList())
        {
            var paid = Math.Round(account.Sum(entry => entry.Amount) * 0.4m, 2);

            if (paid <= 0)
            {
                continue;
            }

            receiptSequence++;
            var paidAt = today.AddHours(11).AddMinutes(receiptSequence);

            creditEntries.Add(new CustomerCreditEntry
            {
                CustomerId = account.Key,
                EntryDate = paidAt,
                Type = CustomerCreditEntryType.Payment,
                Amount = -paid,
                Reference = $"RCP-{paidAt:yyyyMMdd}-{receiptSequence:D4}",
                ShiftId = shifts[^1].Id,
                UserId = cashier.Id,
                Note = "دفعة على الحساب",
                CreatedAt = paidAt
            });

            drawerMovements.Add(new CashDrawerTransaction
            {
                ShiftId = shifts[^1].Id,
                Type = CashDrawerTransactionType.Receipt,
                Amount = paid
            });
        }

        db.SalesInvoices.AddRange(invoices);
        db.CashDrawerTransactions.AddRange(drawerMovements);
        db.Prescriptions.AddRange(prescriptions);
        db.CustomerCreditEntries.AddRange(creditEntries);
        await db.SaveChangesAsync(cancellationToken);

        // Close every shift except today's: expected cash is opening cash plus cash sales minus expenses.
        foreach (var shift in shifts.Where(shift => shift.ClosedAt is not null))
        {
            var cashSales = invoices.Where(invoice => invoice.ShiftId == shift.Id && invoice.PaymentType == PaymentType.Cash).Sum(invoice => invoice.TotalAmount);
            var expenses = drawerMovements.Where(movement => movement.ShiftId == shift.Id && movement.Type == CashDrawerTransactionType.Expense).Sum(movement => movement.Amount);

            shift.ExpectedCash = shift.OpeningCash + cashSales - expenses;
            shift.CountedCash = shift.ExpectedCash + (shift == shifts[^2] ? -5m : 0m);
            shift.Difference = shift.CountedCash - shift.ExpectedCash;
        }

        // ---------------------------------------------------------------- returns

        // Two sales returns and one return taken without an invoice, so the returns screen has data.
        var returnsSource = invoices
            .Where(invoice => invoice.PaymentType == PaymentType.Cash && invoice.Items.Count > 0)
            .OrderByDescending(invoice => invoice.InvoiceDate)
            .Take(2)
            .ToList();

        var salesReturns = new List<SalesReturn>();

        foreach (var invoice in returnsSource)
        {
            var line = invoice.Items.First();
            var factor = line.Item.GetBaseUnitFactor(line.SelectedUnit) ?? 1m;
            var returnQuantity = Math.Min(line.Quantity, 1m);
            var allocation = line.StockAllocations.FirstOrDefault();

            if (allocation is null || returnQuantity <= 0)
            {
                continue;
            }

            var returnedBase = Math.Min(allocation.DedicatedQuantity, returnQuantity * factor);
            var invoiceLines = invoice.Items.OrderBy(item => item.Id).ToList();
            var shares = RefundAllocation.AllocateInvoiceDiscount(
                Math.Max(0m, invoice.Discount - invoiceLines.Sum(item => item.Discount)),
                invoiceLines.Select(item => item.Subtotal).ToList());
            var paidForLine = RefundAllocation.PaidForLine(line.Subtotal, shares[invoiceLines.IndexOf(line)]);
            var refund = RefundAllocation.RefundForReturn(paidForLine, line.Quantity * factor, 0m, returnedBase);

            salesReturns.Add(new SalesReturn
            {
                OriginalInvoiceId = invoice.Id,
                Date = invoice.InvoiceDate.AddHours(2),
                UserId = cashier.Id,
                ShiftId = invoice.ShiftId,
                RefundAmount = refund,
                DebtReduction = 0m,
                CashRefund = refund,
                Items =
                {
                    new SalesReturnItem
                    {
                        SalesInvoiceItemId = line.Id,
                        StockId = allocation.InventoryStockId,
                        Quantity = returnedBase,
                        Restocked = true,
                        RefundAmount = refund
                    }
                }
            });

            invoice.Status = invoice.Items.Count == 1 ? SalesInvoiceStatus.Returned : SalesInvoiceStatus.PartiallyReturned;
        }

        db.SalesReturns.AddRange(salesReturns);

        var generalReturn = new GeneralReturn
        {
            Date = today.AddDays(-2).AddHours(13),
            UserId = pharmacist.Id,
            ShiftId = shifts[^3].Id,
            NetBalance = 34.00m,
            Settled = true,
            Items =
            {
                new GeneralReturnItem
                {
                    ItemId = items[5].Id,
                    Unit = ItemUnit.Box,
                    Quantity = 2,
                    RetailPrice = 40m,
                    DiscountPercent = 15m,
                    CostPerUnit = 34m,
                    ExpiryDate = today.AddMonths(9)
                }
            }
        };

        db.GeneralReturns.Add(generalReturn);
        db.CashDrawerTransactions.Add(new CashDrawerTransaction
        {
            ShiftId = shifts[^3].Id,
            Type = CashDrawerTransactionType.Refund,
            Amount = 34.00m
        });

        // ---------------------------------------------------------------- herbal reference (FR-9)

        var diseaseSeeds = new (string NameEn, string NameAr)[]
        {
            ("Insomnia", "الأرق"),
            ("Indigestion", "عسر الهضم"),
            ("Bloating", "انتفاخ البطن"),
            ("Headache", "الصداع"),
            ("Cough", "السعال"),
            ("Sore throat", "التهاب الحلق"),
            ("Constipation", "الإمساك"),
            ("Nausea", "الغثيان"),
            ("Motion sickness", "دوار الحركة"),
            ("Arthritis", "التهاب المفاصل"),
            ("Kidney stones", "حصوات الكلى"),
            ("Skin inflammation", "التهاب الجلد"),
            ("Mild hyperglycaemia", "ارتفاع سكر الدم البسيط")
        };

        var diseases = diseaseSeeds
            .Select(seed => new Disease { NameEn = seed.NameEn, NameAr = seed.NameAr })
            .ToList();

        db.Diseases.AddRange(diseases);

        // The monographs are reference material for the pharmacist, written in the same plain style as
        // the team's follow-up sheet: what the herb is used for, and the cautions that matter at the counter.
        var monographSeeds = new[]
        {
            new MonographSeed(
                "بابونج", "Chamomile", "Matricaria chamomilla",
                "زيوت طيارة (ألفا-بيسابولول)، فلافونويدات، مواد هلامية",
                "حساسية من نباتات العائلة المركبة (حب العزيز)",
                "يُستخدم تحت إشراف الصيدلي؛ قد يسبب نعاساً",
                "قد يزيد تأثير مضادات التخثر ومهدئات الجهاز العصبي",
                "يُستخدم بحذر في الحمل؛ يُفضّل استشارة الطبيب",
                "قد يقلل التركيز — يُنصح بالحذر عند القيادة",
                "نادراً: حساسية جلدية أو اضطراب بالمعدة",
                "الجرعات الكبيرة قد تسبب غثياناً ودواراً",
                [("الأرق", "كوب قبل النوم", "منقوع: ملعقة صغيرة في كوب ماء مغلي 10 دقائق"), ("عسر الهضم", "كوب بعد الأكل", "منقوع"), ("التهاب الجلد", "غسول موضعي", "كمادات من المنقوع المبرد")]),
            new MonographSeed(
                "نعناع", "Peppermint", "Mentha piperita",
                "منثول، منتون، فلافونويدات",
                "ارتجاع المريء، حصوات المرارة، حساسية المنثول",
                "زيت النعناع النقي لا يُعطى للأطفال تحت 8 سنوات",
                "قد يزيد حرقة المعدة مع مثبطات مضخة البروتون",
                "الاستخدام الموضعي للزيت يُتجنب في الحمل",
                "آمن بالجرعات المعتادة",
                "حرقة معدة عند الحساسين",
                "زيت النعناع بجرعات عالية يسبب اضطراباً معوياً",
                [("عسر الهضم", "كوب بعد الأكل", "منقوع"), ("انتفاخ البطن", "كوب مرتين يومياً", "منقوع"), ("الصداع", "دهان على الصدغين", "زيت مخفف")]),
            new MonographSeed(
                "يانسون", "Anise", "Pimpinella anisum",
                "أنيثول، زيوت طيارة، فلافونويدات",
                "حساسية من العائلة الخيمية",
                "لا يُستخدم الزيت النقي للأطفال",
                "قد يزيد تأثير مضادات التخثر",
                "يُستخدم بحذر في الحمل والرضاعة",
                "آمن بالجرعات المعتادة",
                "نادراً: حساسية جلدية",
                "الزيوت بجرعات عالية قد تسبب تشنجات",
                [("انتفاخ البطن", "كوب بعد الأكل", "منقوع"), ("السعال", "كوب دافئ مرتين يومياً", "منقوع")]),
            new MonographSeed(
                "زنجبيل", "Ginger", "Zingiber officinale",
                "جينجيرول، شوجول، زيوت طيارة",
                "حصوات المرارة، اضطرابات النزيف",
                "الجرعات العالية قد تسبب حرقة معدة",
                "قد يزيد تأثير مضادات التخثر ومضادات الصفائح",
                "آمن بكميات الطعام؛ الجرعات العلاجية تُستشار في الحمل",
                "آمن بالجرعات المعتادة",
                "حرقة معدة وإسهال بجرعات عالية",
                "قد يسبب اضطراباً معوياً",
                [("الغثيان", "نصف ملعقة قبل الأكل", "منقوع أو مسحوق"), ("دوار الحركة", "قبل السفر بنصف ساعة", "منقوع"), ("التهاب المفاصل", "كوب مرتين يومياً", "منقوع")]),
            new MonographSeed(
                "كراوية", "Caraway", "Carum carvi",
                "كارفون، ليمونين، زيوت طيارة",
                "حساسية من العائلة الخيمية",
                "الزيت النقي لا يُستخدم للأطفال",
                "لا تداخلات مهمة بالجرعات المعتادة",
                "يُستخدم بحذر في الحمل",
                "آمن بالجرعات المعتادة",
                "نادراً: حساسية جلدية",
                "الزيوت بجرعات عالية قد تسبب تشنجات",
                [("انتفاخ البطن", "كوب بعد الأكل", "منقوع"), ("عسر الهضم", "كوب بعد الأكل", "منقوع")]),
            new MonographSeed(
                "سنا", "Senna", "Senna alexandrina",
                "سينوزيدات أ وب، أنثراكينونات",
                "انسداد الأمعاء، التهاب القولون التقرحي، البواسير الحادة",
                "لا يُستخدم أكثر من أسبوع دون إشراف؛ يسبب مغصاً",
                "قد يقلل امتصاص الأدوية مع الاستخدام المتزامن",
                "يُمنع في الحمل والرضاعة",
                "آمن بالجرعات المعتادة",
                "مغص وإسهال، وقد يسبب اضطراباً في الأملاح",
                "الإسهال الشديد وفقد السوائل",
                [("الإمساك", "كوب قبل النوم", "منقوع: ملعقة صغيرة في كوب ماء دافئ")]),
            new MonographSeed(
                "عرقسوس", "Liquorice", "Glycyrrhiza glabra",
                "جليسيريزين، فلافونويدات، سكريات",
                "ارتفاع ضغط الدم، قصور القلب، قصور الكلى، نقص البوتاسيوم",
                "الاستخدام الطويل يرفع الضغط ويسبب احتباس سوائل",
                "يقلل تأثير مدرات البول ويطيل عمر الكورتيزون",
                "يُمنع في الحمل",
                "قد يسبب احتباس سوائل",
                "احتباس سوائل، ارتفاع ضغط، نقص بوتاسيوم",
                "اضطراب شديد في ضغط الدم والأملاح",
                [("التهاب الحلق", "غرغرة 3 مرات يومياً", "منقوع مخفف")]),
            new MonographSeed(
                "زعتر", "Thyme", "Thymus vulgaris",
                "ثيمول، كارفاكرول، فلافونويدات",
                "حساسية من العائلة الشفوية",
                "الزيت النقي لا يُستخدم للأطفال",
                "لا تداخلات مهمة بالجرعات المعتادة",
                "يُستخدم بحذر في الحمل",
                "آمن بالجرعات المعتادة",
                "نادراً: حساسية جلدية",
                "الزيوت بجرعات عالية قد تسبب اضطراباً معوياً",
                [("السعال", "كوب 3 مرات يومياً", "منقوع"), ("التهاب الحلق", "غرغرة", "منقوع")]),
            new MonographSeed(
                "حلفا بر", "Halfa bar", "Cymbopogon proximus",
                "زيوت طيارة، مركبات فينولية",
                "التهاب الكلى الحاد، الحمل",
                "مدر بولي قوي؛ يُشرب بكثرة الماء معه",
                "قد يقلل تأثير الأدوية التي تعتمد على إفراز كلوي",
                "يُمنع في الحمل",
                "آمن بالجرعات المعتادة",
                "جفاف إذا لم يُشرب ماء كافٍ",
                "الجفاف واضطراب الأملاح",
                [("حصوات الكلى", "كوب 3 مرات يومياً مع ماء وفير", "منقوع")]),
            new MonographSeed(
                "قرفة", "Cinnamon", "Cinnamomum verum",
                "سينامالدهيد، بوليفينولات، ألياف",
                "حساسية، التهاب الكبد النشط (الأنواع الرخيصة بكميات كبيرة)",
                "الأنواع الرديئة تحتوي كومارين؛ لا تُستخدم بكثرة",
                "قد تقلل تأثير مضادات السكر — يُراقب السكر",
                "الكميات الغذائية آمنة؛ الجرعات الكبيرة تُستشار في الحمل",
                "آمن بالجرعات المعتادة",
                "تهيج معدي بجرعات عالية",
                "كميات كبيرة من الكومارين تضر الكبد",
                [("ارتفاع سكر الدم البسيط", "نصف ملعقة مع الأكل", "مسحوق"), ("انتفاخ البطن", "كوب بعد الأكل", "منقوع")])
        };

        foreach (var seed in monographSeeds)
        {
            var monograph = new Monograph
            {
                NameAr = seed.NameAr,
                NameEn = seed.NameEn,
                ScientificName = seed.ScientificName,
                ChemicalConstituents = seed.Constituents,
                Contraindications = seed.Contraindications,
                Warnings = seed.Warnings,
                Interactions = seed.Interactions,
                FertilityPregnancyLactation = seed.Pregnancy,
                DrivingMachines = seed.Driving,
                UndesirableEffects = seed.SideEffects,
                Overdose = seed.Overdose
            };

            foreach (var use in seed.Uses)
            {
                var disease = diseases.First(candidate => candidate.NameAr == use.Disease);

                monograph.Diseases.Add(new DiseaseMonograph
                {
                    Disease = disease,
                    Dose = use.Dose,
                    MethodOfUse = use.Method
                });
            }

            db.Monographs.Add(monograph);
        }

        // ---------------------------------------------------------------- activity log

        // The seeded sales, shifts and returns were not made through the API, so their log lines are
        // written here; from then on the audit decorator records every command on its own.
        var auditEntries = new List<AuditEntry>();

        foreach (var invoice in invoices.OrderByDescending(invoice => invoice.InvoiceDate).Take(12))
        {
            auditEntries.Add(new AuditEntry
            {
                OccurredAt = invoice.InvoiceDate,
                UserId = invoice.UserId,
                UserName = "أحمد سمير",
                Action = "CreateSaleCommand",
                EntityType = "SalesInvoice",
                EntityId = invoice.Id.ToString(),
                Summary = "إتمام عملية بيع"
            });
        }

        foreach (var shift in shifts)
        {
            auditEntries.Add(new AuditEntry
            {
                OccurredAt = shift.OpenedAt,
                UserId = shift.OpenedBy,
                UserName = "أحمد سمير",
                Action = "OpenShiftCommand",
                EntityType = "Shift",
                EntityId = shift.Id.ToString(),
                Summary = "فتح وردية"
            });

            if (shift.ClosedAt is { } closedAt)
            {
                auditEntries.Add(new AuditEntry
                {
                    OccurredAt = closedAt,
                    UserId = shift.OpenedBy,
                    UserName = "أحمد سمير",
                    Action = shift.HandedOverTo is null ? "CloseShiftCommand" : "HandoverShiftCommand",
                    EntityType = "Shift",
                    EntityId = shift.Id.ToString(),
                    Summary = shift.HandedOverTo is null ? "إغلاق وردية" : "تسليم الدرج لموظف آخر"
                });
            }
        }

        foreach (var salesReturn in salesReturns)
        {
            auditEntries.Add(new AuditEntry
            {
                OccurredAt = salesReturn.Date,
                UserId = salesReturn.UserId,
                UserName = "أحمد سمير",
                Action = "CreateSalesReturnCommand",
                EntityType = "SalesReturn",
                EntityId = salesReturn.Id.ToString(),
                Summary = "تسجيل مرتجع بيع"
            });
        }

        auditEntries.Add(new AuditEntry
        {
            OccurredAt = generalReturn.Date,
            UserId = generalReturn.UserId,
            UserName = "سارة أحمد",
            Action = "CreateGeneralReturnCommand",
            EntityType = "GeneralReturn",
            EntityId = generalReturn.Id.ToString(),
            Summary = "تسجيل مرتجع بدون فاتورة"
        });

        db.AuditEntries.AddRange(auditEntries);

        // ---------------------------------------------------------------- medication plans and settings

        db.MedicationPlans.AddRange(
            new MedicationPlan
            {
                CustomerId = customers[0].Id,
                ItemId = items[3].Id,
                UserId = pharmacist.Id,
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
            },
            new MedicationPlan
            {
                CustomerId = customers[1].Id,
                ItemId = items[8].Id,
                UserId = pharmacist.Id,
                Date = today.AddDays(-10),
                StartDate = today.AddDays(-10),
                EndDate = today.AddMonths(2),
                FirstDoseTime = new TimeSpan(8, 0, 0),
                DosesPerDay = 1,
                IntervalHours = 24,
                DoseAmount = 1,
                DoseUnit = DoseUnit.Tablet,
                Notes = "قبل الفطار",
                IsActive = true
            });

        db.Settings.AddRange(
            new Setting { Key = "pharmacy.name", Value = "صيدلية النور" },
            new Setting { Key = "pharmacy.phone", Value = "0233334444" },
            new Setting { Key = "pharmacy.address", Value = "شارع الهرم، الجيزة" },
            new Setting { Key = "receipt.footer", Value = "شكراً لتعاملكم معنا - الشفاء تمنياتنا" },
            // 0 means the pharmacy accepts a return at any time; set it to a number of days to enforce
            // a window. The returns handlers read it on every request.
            new Setting { Key = "returns.windowDays", Value = "0" },
            new Setting { Key = "expiry.alertDays", Value = "90" });

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Seed complete: {Users} users, {Items} items, {Stocks} stock batches, {Customers} patients, {Shifts} shifts, {Invoices} sales.",
            users.Length, items.Length, stocks.Count, customers.Count, shifts.Count, invoices.Count);
    }

    private sealed record MonographSeed(
        string NameAr,
        string NameEn,
        string ScientificName,
        string Constituents,
        string Contraindications,
        string Warnings,
        string Interactions,
        string Pregnancy,
        string Driving,
        string SideEffects,
        string Overdose,
        (string Disease, string Dose, string Method)[] Uses);

    private sealed record ItemSeed(
        string Code,
        string NameAr,
        string NameEn,
        string Barcode,
        ItemCategory Category,
        ItemSubCategory SubCategory,
        UsageMethod UsageMethod,
        ItemOrigin Origin,
        ItemUnit MaxUnit,
        ItemUnit MidUnit,
        ItemUnit MinUnit,
        int MaxToMid,
        int MidToMin,
        int? CompanyIndex,
        int? IngredientIndex,
        bool RequiresPrescription,
        int MinStockLevel,
        decimal Cost,
        decimal Sell)
    {
        public Item ToEntity(Company[] companies, ActiveIngredient[] ingredients)
        {
            var item = new Item
            {
                Code = Code,
                NameAr = NameAr,
                NameEn = NameEn,
                Barcode = Barcode,
                Category = Category,
                SubCategory = SubCategory,
                UsageMethod = UsageMethod,
                Origin = Origin,
                MaxUnit = MaxUnit,
                MidUnit = MidUnit,
                MinUnit = MinUnit,
                MaxToMidAmount = MaxToMid,
                MidToMinAmount = MidToMin,
                Company = CompanyIndex is { } company ? companies[company] : null,
                RequiresPrescription = RequiresPrescription,
                MinStockLevel = MinStockLevel
            };

            if (IngredientIndex is { } ingredient)
            {
                item.ActiveIngredients.Add(new ItemActiveIngredient { ActiveIngredient = ingredients[ingredient] });
            }

            return item;
        }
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
}
