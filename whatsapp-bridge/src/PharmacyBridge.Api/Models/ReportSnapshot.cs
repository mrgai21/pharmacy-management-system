namespace PharmacyBridge.Models;

/// <summary>
/// One copy of the pharmacy's financial numbers as they stood at a moment. The bridge keeps it so the
/// owner can open the reports from anywhere; the pharmacy system stays the place the numbers are made.
/// </summary>
public class ReportSnapshot
{
    public int Id { get; set; }

    /// <summary>Public identifier, so a link never exposes a row number.</summary>
    public Guid PublicId { get; set; } = Guid.NewGuid();

    public string? BranchName { get; set; }

    /// <summary>When the pharmacy system built this copy.</summary>
    public DateTime GeneratedAtUtc { get; set; }

    public DateTime PeriodFrom { get; set; }

    public DateTime PeriodTo { get; set; }

    public decimal SalesTotal { get; set; }

    public int SalesCount { get; set; }

    public decimal PurchasesTotal { get; set; }

    public decimal SupplierOwed { get; set; }

    /// <summary>The whole bundle as the pharmacy sent it, so a new figure never needs a schema change.</summary>
    public string PayloadJson { get; set; } = "{}";

    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
}
