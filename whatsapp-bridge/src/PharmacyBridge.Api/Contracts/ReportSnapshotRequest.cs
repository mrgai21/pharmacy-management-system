using System.ComponentModel.DataAnnotations;

namespace PharmacyBridge.Contracts;

/// <summary>One bar of a chart or one row of a list in the owner's view.</summary>
public sealed class ReportPoint
{
    public string Label { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal Quantity { get; set; }
}

/// <summary>One movement in the pharmacy: a sale, a purchase, a return or a shift.</summary>
public sealed class ReportOperation
{
    public string Kind { get; set; } = string.Empty;

    public string KindLabel { get; set; } = string.Empty;

    public string Reference { get; set; } = string.Empty;

    public DateTime At { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string? Status { get; set; }
}

/// <summary>One medicine on the shelf, with the batch that expires first.</summary>
public sealed class ReportStockLine
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public DateTime? Expiry { get; set; }

    public bool Low { get; set; }
}

/// <summary>
/// The financial copy the pharmacy system uploads. Flat on purpose: every figure is a number the
/// pharmacy already computes, and a missing one arrives as zero rather than breaking the upload.
/// </summary>
public sealed class ReportSnapshotRequest
{
    [MaxLength(200)]
    public string? BranchName { get; set; }

    public DateTime GeneratedAtUtc { get; set; }

    public DateTime PeriodFrom { get; set; }

    public DateTime PeriodTo { get; set; }

    public decimal SalesTotal { get; set; }

    public int SalesCount { get; set; }

    public decimal ReturnsTotal { get; set; }

    public decimal NetSalesTotal { get; set; }

    public decimal CashTotal { get; set; }

    public decimal CardTotal { get; set; }

    public decimal CreditTotal { get; set; }

    public decimal DiscountTotal { get; set; }

    public decimal PurchasesTotal { get; set; }

    public int PurchaseCount { get; set; }

    public decimal SupplierOwed { get; set; }

    public int SuppliersOwedCount { get; set; }

    public decimal DrawerExpected { get; set; }

    public decimal DrawerCounted { get; set; }

    public decimal DrawerDifference { get; set; }

    public int ShiftCount { get; set; }

    public List<ReportPoint> SalesByDay { get; set; } = [];

    public List<ReportPoint> TopItems { get; set; } = [];

    public List<ReportPoint> TopSuppliers { get; set; } = [];

    public List<ReportOperation> Operations { get; set; } = [];

    public List<ReportStockLine> Stock { get; set; } = [];
}

/// <summary>What the pharmacy gets back after an upload.</summary>
public sealed record ReportSnapshotResponse(
    Guid PublicId,
    DateTime ReceivedAtUtc,
    string OwnerPath);
