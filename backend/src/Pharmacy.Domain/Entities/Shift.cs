using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// A register shift: opened with a cash count, closed with a counted drawer and handed over
/// to the next employee (FR-6, US-17).
/// </summary>
[Table("Shifts")]
public class Shift
{
    [Key]
    [Column("ShiftId")]
    public int Id { get; set; }

    [Column("OpenedBy")]
    public int OpenedBy { get; set; }

    [Column("OpenedAt")]
    public DateTime OpenedAt { get; set; }

    [Column("OpeningCash", TypeName = "decimal(18,2)")]
    public decimal OpeningCash { get; set; }

    [Column("ClosedAt")]
    public DateTime? ClosedAt { get; set; }

    [Column("ExpectedCash", TypeName = "decimal(18,2)")]
    public decimal? ExpectedCash { get; set; }

    [Column("CountedCash", TypeName = "decimal(18,2)")]
    public decimal? CountedCash { get; set; }

    [Column("Difference", TypeName = "decimal(18,2)")]
    public decimal? Difference { get; set; }

    [Column("HandedOverTo")]
    public int? HandedOverTo { get; set; }

    public AppUser OpenedByUser { get; set; } = null!;
    public AppUser? HandedOverToUser { get; set; }
    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<SalesReturn> SalesReturns { get; set; } = new List<SalesReturn>();
    public ICollection<GeneralReturn> GeneralReturns { get; set; } = new List<GeneralReturn>();
    public ICollection<CashDrawerTransaction> Transactions { get; set; } = new List<CashDrawerTransaction>();
}
