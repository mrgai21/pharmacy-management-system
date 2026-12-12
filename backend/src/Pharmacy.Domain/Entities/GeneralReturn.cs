using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// Return of items without an original invoice (FR-8): the customer hands items back, optionally
/// takes other items in exchange, and the net balance is settled at the cash drawer.
/// </summary>
[Table("GeneralReturns")]
public class GeneralReturn
{
    [Key]
    [Column("GeneralReturnId")]
    public int Id { get; set; }

    [Column("Date")]
    public DateTime Date { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("ShiftId")]
    public int ShiftId { get; set; }

    /// <summary>The sale created for the items taken in exchange, when there is one.</summary>
    [Column("ExchangeInvoiceId")]
    public int? ExchangeInvoiceId { get; set; }

    /// <summary>Positive when the pharmacy owes the customer, negative when the customer owes the pharmacy.</summary>
    [Column("NetBalance", TypeName = "decimal(18,2)")]
    public decimal NetBalance { get; set; }

    [Column("Settled")]
    public bool Settled { get; set; }

    public AppUser User { get; set; } = null!;
    public Shift Shift { get; set; } = null!;
    public SalesInvoice? ExchangeInvoice { get; set; }
    public ICollection<GeneralReturnItem> Items { get; set; } = new List<GeneralReturnItem>();
}
