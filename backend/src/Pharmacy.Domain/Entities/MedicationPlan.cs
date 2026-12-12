using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// A patient's medication schedule (FR-10.1). This is the record the pharmacy system sends to the
/// online intermediary service, which turns it into WhatsApp reminders. DosesPerDay and
/// IntervalHours describe the rhythm; FirstDoseTime anchors it.
/// </summary>
[Table("MedicationPlans")]
public class MedicationPlan
{
    [Key]
    [Column("MedicationPlanId")]
    public int Id { get; set; }

    [Column("customerId")]
    public int CustomerId { get; set; }

    [Column("itemId")]
    public int ItemId { get; set; }

    /// <summary>The user who created the plan.</summary>
    [Column("userId")]
    public int UserId { get; set; }

    [Column("Date")]
    public DateTime Date { get; set; }

    [Column("StartDate")]
    public DateTime StartDate { get; set; }

    [Column("EndDate")]
    public DateTime EndDate { get; set; }

    [Column("FirstDoseTime")]
    public TimeSpan FirstDoseTime { get; set; }

    [Column("notes")]
    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    [Column("DosesPerDay")]
    public int DosesPerDay { get; set; }

    /// <summary>Hours between doses, when the schedule is interval-based rather than per-day.</summary>
    [Column("IntervalHours", TypeName = "decimal(9,2)")]
    public decimal? IntervalHours { get; set; }

    [Column("DoseAmount", TypeName = "decimal(18,3)")]
    public decimal DoseAmount { get; set; }

    [Column("DoseUnit")]
    public DoseUnit DoseUnit { get; set; }

    /// <summary>The sale line that dispensed this medicine, when the plan came out of a sale.</summary>
    [Column("SalesInvoiceItemId")]
    public int? SalesInvoiceItemId { get; set; }

    public Customer Customer { get; set; } = null!;
    public Item Item { get; set; } = null!;
    public AppUser User { get; set; } = null!;
    public SalesInvoiceItem? SalesInvoiceItem { get; set; }
}
