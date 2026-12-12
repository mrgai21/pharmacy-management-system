namespace Pharmacy.Application.DTOs.Backup;

/// <summary>
/// A portable copy of the pharmacy's data: one JSON document with every table the system needs to run,
/// in dependency order. Credentials are included as hashes because a backup without staff accounts
/// cannot be restored, so the file must be treated as sensitive.
/// </summary>
public sealed record BackupDto(
    string App,
    int SchemaVersion,
    DateTime GeneratedAt,
    BackupCountsDto Counts,
    BackupDataDto Data);

public sealed record BackupCountsDto(
    int Branches,
    int Companies,
    int ActiveIngredients,
    int Suppliers,
    int Items,
    int InventoryStocks,
    int PurchaseInvoices,
    int Customers,
    int Shifts,
    int SalesInvoices,
    int SalesReturns,
    int GeneralReturns,
    int Prescriptions,
    int MedicationPlans,
    int Users,
    int AuditEntries);

public sealed record BackupDataDto(
    IReadOnlyList<BackupBranchDto> Branches,
    IReadOnlyList<BackupCompanyDto> Companies,
    IReadOnlyList<BackupActiveIngredientDto> ActiveIngredients,
    IReadOnlyList<BackupPermissionDto> Permissions,
    IReadOnlyList<BackupUserDto> Users,
    IReadOnlyList<BackupEmployeeDto> Employees,
    IReadOnlyList<BackupSupplierDto> Suppliers,
    IReadOnlyList<BackupItemDto> Items,
    IReadOnlyList<BackupPurchaseInvoiceDto> PurchaseInvoices,
    IReadOnlyList<BackupStockDto> Stocks,
    IReadOnlyList<BackupCustomerDto> Customers,
    IReadOnlyList<BackupShiftDto> Shifts,
    IReadOnlyList<BackupSalesInvoiceDto> SalesInvoices,
    IReadOnlyList<BackupSalesReturnDto> SalesReturns,
    IReadOnlyList<BackupGeneralReturnDto> GeneralReturns,
    IReadOnlyList<BackupPrescriptionDto> Prescriptions,
    IReadOnlyList<BackupMedicationPlanDto> MedicationPlans,
    IReadOnlyList<BackupSettingDto> Settings,
    IReadOnlyList<BackupAuditEntryDto> AuditEntries);

public sealed record BackupBranchDto(int Id, string Name, string? Address, string? Phone, bool IsActive);
public sealed record BackupCompanyDto(int Id, string Name);
public sealed record BackupActiveIngredientDto(int Id, string Name);

public sealed record BackupPermissionDto(int Id, string Key, string Name);

public sealed record BackupUserDto(
    int Id,
    string UserName,
    string PasswordHash,
    string Role,
    int? EmployeeId,
    decimal MaxDiscountPercent,
    bool IsActive,
    IReadOnlyList<string> PermissionKeys);

public sealed record BackupEmployeeDto(
    int Id,
    string FullName,
    string? JobTitle,
    string? Phone,
    DateTime? HireDate,
    int? BranchId);

public sealed record BackupSupplierDto(
    int Id,
    string Code,
    string Name,
    string? Phone1,
    string? Phone2,
    string? Address,
    string? BranchCode);

public sealed record BackupItemDto(
    int Id,
    string Code,
    string NameAr,
    string NameEn,
    string? Barcode,
    string Category,
    string SubCategory,
    string UsageMethod,
    string Origin,
    string MaxUnit,
    string MidUnit,
    string MinUnit,
    int MaxToMidAmount,
    int MidToMinAmount,
    int? CompanyId,
    bool RequiresPrescription,
    bool IsSellingSuspended,
    bool IsPurchasingSuspended,
    int MinStockLevel,
    IReadOnlyList<int> ActiveIngredientIds);

public sealed record BackupPurchaseLineDto(
    int Id,
    int ItemId,
    string UnitUsed,
    decimal Quantity,
    decimal CostUnit,
    decimal SellPrice,
    decimal TotalCost,
    string? Batch,
    DateTime ExpDate);

public sealed record BackupPurchaseInvoiceDto(
    int Id,
    int SupplierId,
    int UserId,
    int BranchId,
    DateTime InvoiceDate,
    string? SupplierInvoiceNo,
    string Status,
    string? Notes,
    decimal SubTotal,
    decimal TotalCost,
    IReadOnlyList<BackupPurchaseLineDto> Lines);

public sealed record BackupStockDto(
    int Id,
    int ItemId,
    int BranchId,
    int? PurchaseInvoiceItemId,
    int? GeneralReturnItemId,
    string? Batch,
    DateTime ExpDate,
    decimal Quantity,
    decimal CostPerBaseUnit);

public sealed record BackupCustomerDto(
    int Id,
    string Code,
    string FullName,
    string? Phone,
    string? Phone2,
    string? Address,
    bool IsActive,
    IReadOnlyList<BackupConditionDto> Conditions);

public sealed record BackupConditionDto(
    int Id,
    string ChronicDisease,
    DateTime? DiagnosedDate,
    string? Notes,
    bool IsActive);

public sealed record BackupShiftDto(
    int Id,
    int OpenedBy,
    DateTime OpenedAt,
    decimal OpeningCash,
    DateTime? ClosedAt,
    decimal? ExpectedCash,
    decimal? CountedCash,
    decimal? Difference,
    int? HandedOverTo);

public sealed record BackupSaleAllocationDto(int StockId, decimal Quantity);

public sealed record BackupSalesLineDto(
    int Id,
    int ItemId,
    string SelectedUnit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Discount,
    decimal Subtotal,
    int? PrescriptionId,
    IReadOnlyList<BackupSaleAllocationDto> Allocations);

public sealed record BackupSalesInvoiceDto(
    int Id,
    int? CustomerId,
    string InvoiceNo,
    DateTime InvoiceDate,
    decimal TotalAmount,
    decimal Discount,
    string PaymentType,
    string? Status,
    int ShiftId,
    int UserId,
    int BranchId,
    IReadOnlyList<BackupSalesLineDto> Lines);

public sealed record BackupSalesReturnLineDto(
    int Id,
    int SalesInvoiceItemId,
    int StockId,
    decimal Quantity,
    bool Restocked);

public sealed record BackupSalesReturnDto(
    int Id,
    int OriginalInvoiceId,
    DateTime Date,
    decimal RefundAmount,
    int UserId,
    int ShiftId,
    IReadOnlyList<BackupSalesReturnLineDto> Lines);

public sealed record BackupGeneralReturnLineDto(
    int Id,
    int ItemId,
    string Unit,
    decimal Quantity,
    decimal RetailPrice,
    decimal DiscountPercent,
    decimal CostPerUnit,
    DateTime ExpiryDate,
    int? StockId);

public sealed record BackupGeneralReturnDto(
    int Id,
    DateTime Date,
    int UserId,
    int ShiftId,
    int? ExchangeInvoiceId,
    decimal NetBalance,
    bool Settled,
    IReadOnlyList<BackupGeneralReturnLineDto> Lines);

public sealed record BackupPrescriptionDto(
    int Id,
    int ItemId,
    int CustomerId,
    string PrescriptionImagePath,
    string? PatientIdCardImagePath,
    string? PatientIdCardNumber,
    int DispensedByUserId,
    DateTime DispensedAt,
    string? Notes);

public sealed record BackupMedicationPlanDto(
    int Id,
    int CustomerId,
    int ItemId,
    int UserId,
    DateTime Date,
    DateTime StartDate,
    DateTime EndDate,
    string FirstDoseTime,
    int DosesPerDay,
    decimal? IntervalHours,
    decimal DoseAmount,
    string DoseUnit,
    string? Notes,
    bool IsActive);

public sealed record BackupSettingDto(string Key, string Value);

public sealed record BackupAuditEntryDto(
    int Id,
    DateTime OccurredAt,
    int? UserId,
    string UserName,
    string Action,
    string? EntityType,
    string? EntityId,
    string Summary);

/// <summary>What a restore wrote, per table.</summary>
public sealed record RestoreSummaryDto(DateTime RestoredAt, BackupCountsDto Written);
