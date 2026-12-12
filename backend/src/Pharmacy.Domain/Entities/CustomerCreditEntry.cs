using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// One line of a patient's account (آجل). A positive amount adds to what the patient owes and a
/// negative amount reduces it, so the balance is always the sum of the lines and a statement can be
/// rebuilt from the record alone (FR-CUS-01, FR-CUS-02).
/// </summary>
[Table("CustomerCreditEntries")]
public class CustomerCreditEntry
{
    [Key]
    [Column("customer_credit_entry_id")]
    public int Id { get; set; }

    [Column("customer_id")]
    public int CustomerId { get; set; }

    [Column("EntryDate")]
    public DateTime EntryDate { get; set; }

    [Column("Type")]
    public CustomerCreditEntryType Type { get; set; }

    [Column("Amount", TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    /// <summary>The invoice number, the receipt number, or whatever the administrator wrote down.</summary>
    [Column("Reference")]
    [MaxLength(40)]
    public string? Reference { get; set; }

    [Column("SalesInvoiceId")]
    public int? SalesInvoiceId { get; set; }

    [Column("SalesReturnId")]
    public int? SalesReturnId { get; set; }

    [Column("ShiftId")]
    public int? ShiftId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("Note")]
    [MaxLength(300)]
    public string? Note { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public SalesInvoice? SalesInvoice { get; set; }
    public SalesReturn? SalesReturn { get; set; }
    public Shift? Shift { get; set; }
    public AppUser User { get; set; } = null!;
}
