using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// One exchange at the counter: the patient hands over medicines and takes others from the shelf. The
/// outgoing part is a real sales invoice; this row is the record that ties the two sides together and
/// carries the balance.
/// </summary>
[Table("TradeIns")]
public class TradeIn
{
    [Key]
    [Column("TradeInId")]
    public int Id { get; set; }

    /// <summary>Optional: the balance can still be paid to a walk-in customer in cash.</summary>
    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("BranchId")]
    public int BranchId { get; set; }

    /// <summary>The shift the exchange happened in; the outgoing side is a sale, so it needs one.</summary>
    [Column("ShiftId")]
    public int? ShiftId { get; set; }

    /// <summary>The sales invoice for what the patient took from the shelf.</summary>
    [Column("SalesInvoiceId")]
    public int? SalesInvoiceId { get; set; }

    [Column("Date")]
    public DateTime Date { get; set; }

    /// <summary>What the pharmacy agreed the incoming medicines are worth.</summary>
    [Column("IncomingTotal", TypeName = "decimal(18,2)")]
    public decimal IncomingTotal { get; set; }

    /// <summary>What the patient took from the shelf, at the selling price.</summary>
    [Column("OutgoingTotal", TypeName = "decimal(18,2)")]
    public decimal OutgoingTotal { get; set; }

    /// <summary>Incoming minus outgoing: positive is owed to the patient, negative is owed by them.</summary>
    [Column("NetAmount", TypeName = "decimal(18,2)")]
    public decimal NetAmount { get; set; }

    [Column("Notes")]
    [MaxLength(500)]
    public string? Notes { get; set; }

    public Customer? Customer { get; set; }
    public AppUser User { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
    public Shift? Shift { get; set; }
    public SalesInvoice? SalesInvoice { get; set; }
    public ICollection<TradeInItem> Items { get; set; } = new List<TradeInItem>();
}
