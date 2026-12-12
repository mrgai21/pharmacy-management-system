using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>A sale made at the POS (FR-3.1, US-07). Belongs to a shift and a branch.</summary>
[Table("SalesInvoices")]
public class SalesInvoice
{
    [Key]
    [Column("sales_invoice_id")]
    public int Id { get; set; }

    /// <summary>Null for a walk-in customer.</summary>
    [Column("customer_id")]
    public int? CustomerId { get; set; }

    [Column("InvoiceNo")]
    [MaxLength(40)]
    public string InvoiceNo { get; set; } = string.Empty;

    [Column("InvoiceDate")]
    public DateTime InvoiceDate { get; set; }

    [Column("total_amount", TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Column("Discount", TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column("PaymentType")]
    public PaymentType PaymentType { get; set; }

    [Column("Status")]
    public SalesInvoiceStatus? Status { get; set; }

    [Column("ShiftId")]
    public int ShiftId { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("branch_id")]
    public int BranchId { get; set; }

    public Customer? Customer { get; set; }
    public Shift Shift { get; set; } = null!;
    public AppUser User { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
    public ICollection<SalesInvoiceItem> Items { get; set; } = new List<SalesInvoiceItem>();
    public ICollection<SalesReturn> SalesReturns { get; set; } = new List<SalesReturn>();
    public ICollection<GeneralReturn> GeneralReturns { get; set; } = new List<GeneralReturn>();
}
