using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>A return against an original sales invoice (FR-3.3, US-08).</summary>
[Table("SalesReturns")]
public class SalesReturn
{
    [Key]
    [Column("SalesReturnId")]
    public int Id { get; set; }

    [Column("OriginalInvoiceId")]
    public int OriginalInvoiceId { get; set; }

    [Column("Date")]
    public DateTime Date { get; set; }

    [Column("RefundAmount", TypeName = "decimal(18,2)")]
    public decimal RefundAmount { get; set; }

    // Null on older returns whose settlement was not recorded separately.
    [Column("DebtReduction", TypeName = "decimal(18,2)")]
    public decimal? DebtReduction { get; set; }

    [Column("CashRefund", TypeName = "decimal(18,2)")]
    public decimal? CashRefund { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("ShiftId")]
    public int ShiftId { get; set; }

    public SalesInvoice OriginalInvoice { get; set; } = null!;
    public AppUser User { get; set; } = null!;
    public Shift Shift { get; set; } = null!;
    public ICollection<SalesReturnItem> Items { get; set; } = new List<SalesReturnItem>();
}
