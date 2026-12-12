using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.DTOs.Backup;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

/// <summary>
/// The whole database as one document, and back again. The export loads each table with the includes it
/// needs and maps to plain records, so the file does not depend on EF or on the provider. The restore
/// writes into an empty database in dependency order, letting the database assign new ids and remapping
/// every reference as it goes; that is what makes a backup portable between machines.
/// </summary>
public sealed class BackupRepository : IBackupRepository
{
    private const int SchemaVersion = 1;

    private readonly PharmacyDbContext _db;

    public BackupRepository(PharmacyDbContext db) => _db = db;

    public async Task<BackupDto> ExportAsync(CancellationToken cancellationToken)
    {
        var branches = await _db.Branches.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupBranchDto(x.Id, x.Name, x.Address, x.Phone, x.IsActive))
            .ToListAsync(cancellationToken);

        var companies = await _db.Companies.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupCompanyDto(x.Id, x.Name))
            .ToListAsync(cancellationToken);

        var ingredients = await _db.ActiveIngredients.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupActiveIngredientDto(x.Id, x.Name))
            .ToListAsync(cancellationToken);

        var permissions = await _db.Permissions.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupPermissionDto(x.Id, x.Key, x.Name))
            .ToListAsync(cancellationToken);

        var employees = await _db.Employees.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupEmployeeDto(x.Id, x.FullName, x.JobTitle, x.Phone, x.HireDate, x.BranchId))
            .ToListAsync(cancellationToken);

        var users = await _db.AppUsers.AsNoTracking()
            .Include(x => x.Permissions).ThenInclude(x => x.Permission)
            .OrderBy(x => x.Id)
            .Select(x => new BackupUserDto(
                x.Id,
                x.UserName,
                x.PasswordHash,
                x.Role.ToString(),
                x.EmployeeId,
                x.MaxDiscountPercent,
                x.IsActive,
                x.Permissions.Select(p => p.Permission.Key).ToList()))
            .ToListAsync(cancellationToken);

        var suppliers = await _db.Suppliers.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupSupplierDto(x.Id, x.Code, x.Name, x.Phone1, x.Phone2, x.Address, x.BranchCode))
            .ToListAsync(cancellationToken);

        var items = await _db.Items.AsNoTracking()
            .Include(x => x.ActiveIngredients)
            .OrderBy(x => x.Id)
            .Select(x => new BackupItemDto(
                x.Id,
                x.Code,
                x.NameAr,
                x.NameEn ?? string.Empty,
                x.Barcode,
                x.Category.ToString(),
                x.SubCategory.ToString(),
                x.UsageMethod.ToString(),
                x.Origin.ToString(),
                x.MaxUnit.ToString(),
                x.MidUnit.ToString(),
                x.MinUnit.ToString(),
                x.MaxToMidAmount,
                x.MidToMinAmount,
                x.CompanyId,
                x.RequiresPrescription,
                x.IsSellingSuspended,
                x.IsPurchasingSuspended,
                x.MinStockLevel,
                x.ActiveIngredients.Select(link => link.ActiveIngredientId).ToList()))
            .ToListAsync(cancellationToken);

        var purchaseInvoices = await _db.PurchaseInvoices.AsNoTracking()
            .Include(x => x.Items)
            .OrderBy(x => x.Id)
            .Select(x => new BackupPurchaseInvoiceDto(
                x.Id,
                x.SupplierId,
                x.UserId,
                x.BranchId,
                x.InvoiceDate,
                x.SupplierInvoiceNo,
                x.Status.ToString(),
                x.Notes,
                x.SubTotal,
                x.TotalCost,
                x.Items.OrderBy(line => line.Id).Select(line => new BackupPurchaseLineDto(
                    line.Id,
                    line.ItemId,
                    line.UnitUsed.ToString(),
                    line.Quantity,
                    line.CostUnit,
                    line.SellPrice,
                    line.TotalCost,
                    line.Batch,
                    line.ExpDate)).ToList()))
            .ToListAsync(cancellationToken);

        var stocks = await _db.InventoryStocks.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupStockDto(
                x.Id,
                x.ItemId,
                x.BranchId,
                x.PurchaseInvoiceItemId,
                x.GeneralReturnItemId,
                x.Batch,
                x.ExpDate,
                x.Quantity,
                x.CostPerBaseUnit))
            .ToListAsync(cancellationToken);

        var customers = await _db.Customers.AsNoTracking()
            .Include(x => x.Conditions)
            .OrderBy(x => x.Id)
            .Select(x => new BackupCustomerDto(
                x.Id,
                x.Code,
                x.FullName,
                x.Phone,
                x.Phone2,
                x.Address,
                x.IsActive,
                x.Conditions.OrderBy(condition => condition.Id).Select(condition => new BackupConditionDto(
                    condition.Id,
                    condition.ChronicDisease.ToString(),
                    condition.DiagnosedDate,
                    condition.Notes,
                    condition.IsActive)).ToList()))
            .ToListAsync(cancellationToken);

        var shifts = await _db.Shifts.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupShiftDto(
                x.Id,
                x.OpenedBy,
                x.OpenedAt,
                x.OpeningCash,
                x.ClosedAt,
                x.ExpectedCash,
                x.CountedCash,
                x.Difference,
                x.HandedOverTo))
            .ToListAsync(cancellationToken);

        var salesInvoices = await _db.SalesInvoices.AsNoTracking()
            .Include(x => x.Items).ThenInclude(line => line.StockAllocations)
            .OrderBy(x => x.Id)
            .Select(x => new BackupSalesInvoiceDto(
                x.Id,
                x.CustomerId,
                x.InvoiceNo,
                x.InvoiceDate,
                x.TotalAmount,
                x.Discount,
                x.PaymentType.ToString(),
                x.Status != null ? x.Status.ToString() : null,
                x.ShiftId,
                x.UserId,
                x.BranchId,
                x.Items.OrderBy(line => line.Id).Select(line => new BackupSalesLineDto(
                    line.Id,
                    line.ItemId,
                    line.SelectedUnit.ToString(),
                    line.Quantity,
                    line.UnitPrice,
                    line.Discount,
                    line.Subtotal,
                    line.PrescriptionId,
                    line.StockAllocations.Select(allocation => new BackupSaleAllocationDto(
                        allocation.InventoryStockId,
                        allocation.DedicatedQuantity)).ToList())).ToList()))
            .ToListAsync(cancellationToken);

        var salesReturns = await _db.SalesReturns.AsNoTracking()
            .Include(x => x.Items)
            .OrderBy(x => x.Id)
            .Select(x => new BackupSalesReturnDto(
                x.Id,
                x.OriginalInvoiceId,
                x.Date,
                x.RefundAmount,
                x.UserId,
                x.ShiftId,
                x.Items.OrderBy(line => line.Id).Select(line => new BackupSalesReturnLineDto(
                    line.Id,
                    line.SalesInvoiceItemId,
                    line.StockId,
                    line.Quantity,
                    line.Restocked)).ToList()))
            .ToListAsync(cancellationToken);

        var generalReturns = await _db.GeneralReturns.AsNoTracking()
            .Include(x => x.Items)
            .OrderBy(x => x.Id)
            .Select(x => new BackupGeneralReturnDto(
                x.Id,
                x.Date,
                x.UserId,
                x.ShiftId,
                x.ExchangeInvoiceId,
                x.NetBalance,
                x.Settled,
                x.Items.OrderBy(line => line.Id).Select(line => new BackupGeneralReturnLineDto(
                    line.Id,
                    line.ItemId,
                    line.Unit.ToString(),
                    line.Quantity,
                    line.RetailPrice,
                    line.DiscountPercent,
                    line.CostPerUnit,
                    line.ExpiryDate,
                    line.Stock != null ? line.Stock.Id : (int?)null)).ToList()))
            .ToListAsync(cancellationToken);

        var prescriptions = await _db.Prescriptions.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupPrescriptionDto(
                x.Id,
                x.ItemId,
                x.CustomerId,
                x.PrescriptionImagePath,
                x.PatientIdCardImagePath,
                x.PatientIdCardNumber,
                x.DispensedByUserId,
                x.DispensedAt,
                x.Notes))
            .ToListAsync(cancellationToken);

        var medicationPlans = await _db.MedicationPlans.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupMedicationPlanDto(
                x.Id,
                x.CustomerId,
                x.ItemId,
                x.UserId,
                x.Date,
                x.StartDate,
                x.EndDate,
                x.FirstDoseTime.ToString(),
                x.DosesPerDay,
                x.IntervalHours,
                x.DoseAmount,
                x.DoseUnit.ToString(),
                x.Notes,
                x.IsActive))
            .ToListAsync(cancellationToken);

        var settings = await _db.Settings.AsNoTracking().OrderBy(x => x.Key)
            .Select(x => new BackupSettingDto(x.Key, x.Value))
            .ToListAsync(cancellationToken);

        var auditEntries = await _db.AuditEntries.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new BackupAuditEntryDto(
                x.Id,
                x.OccurredAt,
                x.UserId,
                x.UserName,
                x.Action,
                x.EntityType,
                x.EntityId,
                x.Summary))
            .ToListAsync(cancellationToken);

        var counts = new BackupCountsDto(
            branches.Count,
            companies.Count,
            ingredients.Count,
            suppliers.Count,
            items.Count,
            stocks.Count,
            purchaseInvoices.Count,
            customers.Count,
            shifts.Count,
            salesInvoices.Count,
            salesReturns.Count,
            generalReturns.Count,
            prescriptions.Count,
            medicationPlans.Count,
            users.Count,
            auditEntries.Count);

        return new BackupDto(
            "pharmacy-management-system",
            SchemaVersion,
            DateTime.UtcNow,
            counts,
            new BackupDataDto(
                branches,
                companies,
                ingredients,
                permissions,
                users,
                employees,
                suppliers,
                items,
                purchaseInvoices,
                stocks,
                customers,
                shifts,
                salesInvoices,
                salesReturns,
                generalReturns,
                prescriptions,
                medicationPlans,
                settings,
                auditEntries));
    }

    public Task<bool> HasDataAsync(CancellationToken cancellationToken) =>
        _db.AppUsers.AnyAsync(cancellationToken);

    public async Task<RestoreSummaryDto> RestoreAsync(BackupDto backup, CancellationToken cancellationToken)
    {
        var data = backup.Data;

        // Every id in the file is remapped to the id the database assigns here, so the same file
        // restores into any database regardless of what came before it.
        var branches = new Dictionary<int, Branch>();
        var companies = new Dictionary<int, Company>();
        var ingredients = new Dictionary<int, ActiveIngredient>();
        var permissions = new Dictionary<string, Permission>();
        var employees = new Dictionary<int, Employee>();
        var users = new Dictionary<int, AppUser>();
        var suppliers = new Dictionary<int, Supplier>();
        var items = new Dictionary<int, Item>();
        var purchaseLines = new Dictionary<int, PurchaseInvoiceItem>();
        var stocks = new Dictionary<int, InventoryStock>();
        var customers = new Dictionary<int, Customer>();
        var shifts = new Dictionary<int, Shift>();
        var salesLines = new Dictionary<int, SalesInvoiceItem>();
        var salesInvoices = new Dictionary<int, SalesInvoice>();
        var generalReturnLines = new Dictionary<int, GeneralReturnItem>();

        foreach (var permission in data.Permissions)
        {
            permissions[permission.Key] = new Permission { Key = permission.Key, Name = permission.Name };
        }

        _db.Permissions.AddRange(permissions.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var branch in data.Branches)
        {
            branches[branch.Id] = new Branch
            {
                Name = branch.Name,
                Address = branch.Address,
                Phone = branch.Phone,
                IsActive = branch.IsActive
            };
        }

        foreach (var company in data.Companies)
        {
            companies[company.Id] = new Company { Name = company.Name };
        }

        foreach (var ingredient in data.ActiveIngredients)
        {
            ingredients[ingredient.Id] = new ActiveIngredient { Name = ingredient.Name };
        }

        _db.Branches.AddRange(branches.Values);
        _db.Companies.AddRange(companies.Values);
        _db.ActiveIngredients.AddRange(ingredients.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var employee in data.Employees)
        {
            employees[employee.Id] = new Employee
            {
                FullName = employee.FullName,
                JobTitle = employee.JobTitle,
                Phone = employee.Phone,
                HireDate = employee.HireDate,
                BranchId = employee.BranchId is { } branchId && branches.TryGetValue(branchId, out var branch)
                    ? branch.Id
                    : null
            };
        }

        _db.Employees.AddRange(employees.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var user in data.Users)
        {
            var entity = new AppUser
            {
                UserName = user.UserName,
                PasswordHash = user.PasswordHash,
                Role = Enum.Parse<UserRole>(user.Role),
                EmployeeId = user.EmployeeId is { } employeeId && employees.TryGetValue(employeeId, out var employee)
                    ? employee.Id
                    : null,
                MaxDiscountPercent = user.MaxDiscountPercent,
                IsActive = user.IsActive
            };

            foreach (var key in user.PermissionKeys)
            {
                if (permissions.TryGetValue(key, out var permission))
                {
                    entity.Permissions.Add(new UserPermission { Permission = permission });
                }
            }

            users[user.Id] = entity;
        }

        _db.AppUsers.AddRange(users.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var supplier in data.Suppliers)
        {
            suppliers[supplier.Id] = new Supplier
            {
                Code = supplier.Code,
                Name = supplier.Name,
                Phone1 = supplier.Phone1,
                Phone2 = supplier.Phone2,
                Address = supplier.Address,
                BranchCode = supplier.BranchCode
            };
        }

        _db.Suppliers.AddRange(suppliers.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var item in data.Items)
        {
            var entity = new Item
            {
                Code = item.Code,
                NameAr = item.NameAr,
                NameEn = item.NameEn,
                Barcode = item.Barcode,
                Category = Enum.Parse<ItemCategory>(item.Category),
                SubCategory = Enum.Parse<ItemSubCategory>(item.SubCategory),
                UsageMethod = Enum.Parse<UsageMethod>(item.UsageMethod),
                Origin = Enum.Parse<ItemOrigin>(item.Origin),
                MaxUnit = Enum.Parse<ItemUnit>(item.MaxUnit),
                MidUnit = Enum.Parse<ItemUnit>(item.MidUnit),
                MinUnit = Enum.Parse<ItemUnit>(item.MinUnit),
                MaxToMidAmount = item.MaxToMidAmount,
                MidToMinAmount = item.MidToMinAmount,
                RequiresPrescription = item.RequiresPrescription,
                IsSellingSuspended = item.IsSellingSuspended,
                IsPurchasingSuspended = item.IsPurchasingSuspended,
                MinStockLevel = item.MinStockLevel,
                CompanyId = item.CompanyId is { } companyId && companies.TryGetValue(companyId, out var company)
                    ? company.Id
                    : null
            };

            foreach (var ingredientId in item.ActiveIngredientIds)
            {
                if (ingredients.TryGetValue(ingredientId, out var ingredient))
                {
                    entity.ActiveIngredients.Add(new ItemActiveIngredient { ActiveIngredient = ingredient });
                }
            }

            items[item.Id] = entity;
        }

        _db.Items.AddRange(items.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var invoice in data.PurchaseInvoices)
        {
            var entity = new PurchaseInvoice
            {
                SupplierId = suppliers.TryGetValue(invoice.SupplierId, out var supplier)
                    ? supplier.Id
                    : suppliers.Values.First().Id,
                UserId = users.TryGetValue(invoice.UserId, out var user) ? user.Id : users.Values.First().Id,
                BranchId = branches.TryGetValue(invoice.BranchId, out var branch) ? branch.Id : branches.Values.First().Id,
                InvoiceDate = invoice.InvoiceDate,
                SupplierInvoiceNo = invoice.SupplierInvoiceNo,
                Status = Enum.Parse<PurchaseInvoiceStatus>(invoice.Status),
                Notes = invoice.Notes,
                SubTotal = invoice.SubTotal,
                TotalCost = invoice.TotalCost
            };

            foreach (var line in invoice.Lines)
            {
                if (!items.TryGetValue(line.ItemId, out var item))
                {
                    continue;
                }

                var lineEntity = new PurchaseInvoiceItem
                {
                    ItemId = item.Id,
                    UnitUsed = Enum.Parse<ItemUnit>(line.UnitUsed),
                    Quantity = line.Quantity,
                    CostUnit = line.CostUnit,
                    SellPrice = line.SellPrice,
                    TotalCost = line.TotalCost,
                    Batch = line.Batch,
                    ExpDate = line.ExpDate
                };

                entity.Items.Add(lineEntity);
                purchaseLines[line.Id] = lineEntity;
            }

            _db.PurchaseInvoices.Add(entity);
        }

        await _db.SaveChangesAsync(cancellationToken);

        foreach (var stock in data.Stocks)
        {
            if (!items.TryGetValue(stock.ItemId, out var item))
            {
                continue;
            }

            var entity = new InventoryStock
            {
                ItemId = item.Id,
                BranchId = branches.TryGetValue(stock.BranchId, out var branch) ? branch.Id : branches.Values.First().Id,
                PurchaseInvoiceItemId = stock.PurchaseInvoiceItemId is { } lineId &&
                                        purchaseLines.TryGetValue(lineId, out var purchaseLine)
                    ? purchaseLine.Id
                    : null,
                Batch = stock.Batch,
                ExpDate = stock.ExpDate,
                Quantity = stock.Quantity,
                CostPerBaseUnit = stock.CostPerBaseUnit
            };

            stocks[stock.Id] = entity;
        }

        _db.InventoryStocks.AddRange(stocks.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var customer in data.Customers)
        {
            var entity = new Customer
            {
                Code = customer.Code,
                FullName = customer.FullName,
                Phone = customer.Phone,
                Phone2 = customer.Phone2,
                Address = customer.Address,
                IsActive = customer.IsActive
            };

            foreach (var condition in customer.Conditions)
            {
                entity.Conditions.Add(new CustomerCondition
                {
                    ChronicDisease = Enum.Parse<ChronicDisease>(condition.ChronicDisease),
                    DiagnosedDate = condition.DiagnosedDate,
                    Notes = condition.Notes,
                    IsActive = condition.IsActive
                });
            }

            customers[customer.Id] = entity;
        }

        _db.Customers.AddRange(customers.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var shift in data.Shifts)
        {
            shifts[shift.Id] = new Shift
            {
                OpenedBy = users.TryGetValue(shift.OpenedBy, out var opener) ? opener.Id : users.Values.First().Id,
                OpenedAt = shift.OpenedAt,
                OpeningCash = shift.OpeningCash,
                ClosedAt = shift.ClosedAt,
                ExpectedCash = shift.ExpectedCash,
                CountedCash = shift.CountedCash,
                Difference = shift.Difference,
                HandedOverTo = shift.HandedOverTo is { } handedTo && users.TryGetValue(handedTo, out var receiver)
                    ? receiver.Id
                    : null
            };
        }

        _db.Shifts.AddRange(shifts.Values);
        await _db.SaveChangesAsync(cancellationToken);

        foreach (var invoice in data.SalesInvoices)
        {
            var entity = new SalesInvoice
            {
                CustomerId = invoice.CustomerId is { } customerId && customers.TryGetValue(customerId, out var customer)
                    ? customer.Id
                    : null,
                InvoiceNo = invoice.InvoiceNo,
                InvoiceDate = invoice.InvoiceDate,
                TotalAmount = invoice.TotalAmount,
                Discount = invoice.Discount,
                PaymentType = Enum.Parse<PaymentType>(invoice.PaymentType),
                Status = invoice.Status is null ? null : Enum.Parse<SalesInvoiceStatus>(invoice.Status),
                ShiftId = shifts.TryGetValue(invoice.ShiftId, out var shift) ? shift.Id : shifts.Values.First().Id,
                UserId = users.TryGetValue(invoice.UserId, out var user) ? user.Id : users.Values.First().Id,
                BranchId = branches.TryGetValue(invoice.BranchId, out var branch) ? branch.Id : branches.Values.First().Id
            };

            foreach (var line in invoice.Lines)
            {
                if (!items.TryGetValue(line.ItemId, out var item))
                {
                    continue;
                }

                var lineEntity = new SalesInvoiceItem
                {
                    ItemId = item.Id,
                    SelectedUnit = Enum.Parse<ItemUnit>(line.SelectedUnit),
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    Discount = line.Discount,
                    Subtotal = line.Subtotal
                };

                foreach (var allocation in line.Allocations)
                {
                    if (stocks.TryGetValue(allocation.StockId, out var stock))
                    {
                        lineEntity.StockAllocations.Add(new SalesInvoiceItemStock
                        {
                            InventoryStockId = stock.Id,
                            DedicatedQuantity = allocation.Quantity
                        });
                    }
                }

                entity.Items.Add(lineEntity);
                salesLines[line.Id] = lineEntity;
            }

            salesInvoices[invoice.Id] = entity;
            _db.SalesInvoices.Add(entity);
        }

        await _db.SaveChangesAsync(cancellationToken);

        foreach (var prescription in data.Prescriptions)
        {
            if (!items.TryGetValue(prescription.ItemId, out var item) ||
                !customers.TryGetValue(prescription.CustomerId, out var customer))
            {
                continue;
            }

            _db.Prescriptions.Add(new Prescription
            {
                ItemId = item.Id,
                CustomerId = customer.Id,
                PrescriptionImagePath = prescription.PrescriptionImagePath,
                PatientIdCardImagePath = prescription.PatientIdCardImagePath,
                PatientIdCardNumber = prescription.PatientIdCardNumber,
                DispensedByUserId = users.TryGetValue(prescription.DispensedByUserId, out var dispenser)
                    ? dispenser.Id
                    : users.Values.First().Id,
                DispensedAt = prescription.DispensedAt,
                Notes = prescription.Notes
            });
        }

        await _db.SaveChangesAsync(cancellationToken);

        foreach (var salesReturn in data.SalesReturns)
        {
            if (!salesInvoices.TryGetValue(salesReturn.OriginalInvoiceId, out var invoice))
            {
                continue;
            }

            var entity = new SalesReturn
            {
                OriginalInvoiceId = invoice.Id,
                Date = salesReturn.Date,
                RefundAmount = salesReturn.RefundAmount,
                UserId = users.TryGetValue(salesReturn.UserId, out var user) ? user.Id : users.Values.First().Id,
                ShiftId = shifts.TryGetValue(salesReturn.ShiftId, out var shift) ? shift.Id : shifts.Values.First().Id
            };

            foreach (var line in salesReturn.Lines)
            {
                if (!salesLines.TryGetValue(line.SalesInvoiceItemId, out var saleLine) ||
                    !stocks.TryGetValue(line.StockId, out var stock))
                {
                    continue;
                }

                entity.Items.Add(new SalesReturnItem
                {
                    SalesInvoiceItemId = saleLine.Id,
                    StockId = stock.Id,
                    Quantity = line.Quantity,
                    Restocked = line.Restocked
                });
            }

            _db.SalesReturns.Add(entity);
        }

        await _db.SaveChangesAsync(cancellationToken);

        foreach (var generalReturn in data.GeneralReturns)
        {
            var entity = new GeneralReturn
            {
                Date = generalReturn.Date,
                UserId = users.TryGetValue(generalReturn.UserId, out var user) ? user.Id : users.Values.First().Id,
                ShiftId = shifts.TryGetValue(generalReturn.ShiftId, out var shift) ? shift.Id : shifts.Values.First().Id,
                ExchangeInvoiceId = generalReturn.ExchangeInvoiceId is { } exchangeId &&
                                    salesInvoices.TryGetValue(exchangeId, out var exchange)
                    ? exchange.Id
                    : null,
                NetBalance = generalReturn.NetBalance,
                Settled = generalReturn.Settled
            };

            foreach (var line in generalReturn.Lines)
            {
                if (!items.TryGetValue(line.ItemId, out var item))
                {
                    continue;
                }

                var lineEntity = new GeneralReturnItem
                {
                    ItemId = item.Id,
                    Unit = Enum.Parse<ItemUnit>(line.Unit),
                    Quantity = line.Quantity,
                    RetailPrice = line.RetailPrice,
                    DiscountPercent = line.DiscountPercent,
                    CostPerUnit = line.CostPerUnit,
                    ExpiryDate = line.ExpiryDate
                };

                if (line.StockId is { } stockId && stocks.TryGetValue(stockId, out var stock))
                {
                    lineEntity.Stock = stock;
                }

                entity.Items.Add(lineEntity);
                generalReturnLines[line.Id] = lineEntity;
            }

            _db.GeneralReturns.Add(entity);
        }

        await _db.SaveChangesAsync(cancellationToken);

        foreach (var plan in data.MedicationPlans)
        {
            if (!items.TryGetValue(plan.ItemId, out var item) ||
                !customers.TryGetValue(plan.CustomerId, out var customer))
            {
                continue;
            }

            _db.MedicationPlans.Add(new MedicationPlan
            {
                CustomerId = customer.Id,
                ItemId = item.Id,
                UserId = users.TryGetValue(plan.UserId, out var user) ? user.Id : users.Values.First().Id,
                Date = plan.Date,
                StartDate = plan.StartDate,
                EndDate = plan.EndDate,
                FirstDoseTime = TimeSpan.Parse(plan.FirstDoseTime),
                DosesPerDay = plan.DosesPerDay,
                IntervalHours = plan.IntervalHours,
                DoseAmount = plan.DoseAmount,
                DoseUnit = Enum.Parse<DoseUnit>(plan.DoseUnit),
                Notes = plan.Notes,
                IsActive = plan.IsActive
            });
        }

        foreach (var setting in data.Settings)
        {
            _db.Settings.Add(new Setting { Key = setting.Key, Value = setting.Value });
        }

        foreach (var entry in data.AuditEntries)
        {
            _db.AuditEntries.Add(new AuditEntry
            {
                OccurredAt = entry.OccurredAt,
                UserId = entry.UserId is { } userId && users.TryGetValue(userId, out var user) ? user.Id : null,
                UserName = entry.UserName,
                Action = entry.Action,
                EntityType = entry.EntityType,
                EntityId = entry.EntityId,
                Summary = entry.Summary
            });
        }

        await _db.SaveChangesAsync(cancellationToken);

        var written = new BackupCountsDto(
            branches.Count,
            companies.Count,
            ingredients.Count,
            suppliers.Count,
            items.Count,
            stocks.Count,
            data.PurchaseInvoices.Count,
            customers.Count,
            shifts.Count,
            salesInvoices.Count,
            data.SalesReturns.Count,
            data.GeneralReturns.Count,
            data.Prescriptions.Count,
            data.MedicationPlans.Count,
            users.Count,
            data.AuditEntries.Count);

        return new RestoreSummaryDto(DateTime.UtcNow, written);
    }
}
