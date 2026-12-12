using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// Purchase invoice from a supplier (FR-2.1, US-06). Confirming it creates the stock batches.
/// Drafts are the "incomplete" invoices the team's requirements ask to keep.
/// </summary>
[Table("PurchaseInvoices")]
public class PurchaseInvoice
{
    [Key]
    [Column("purchase_invoice_id")]
    public int Id { get; set; }

    [Column("supplier_id")]
    public int SupplierId { get; set; }

    /// <summary>The supplier's own invoice number, for reconciliation.</summary>
    [Column("SupplierInvoiceNo")]
    [MaxLength(80)]
    public string? SupplierInvoiceNo { get; set; }

    [Column("InvoiceDate")]
    public DateTime InvoiceDate { get; set; }

    [Column("status")]
    public PurchaseInvoiceStatus Status { get; set; } = PurchaseInvoiceStatus.Draft;

    [Column("notes")]
    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Column("SubTotal", TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column("Discount", TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column("Expenses", TypeName = "decimal(18,2)")]
    public decimal Expenses { get; set; }

    [Column("Tax", TypeName = "decimal(18,2)")]
    public decimal Tax { get; set; }

    [Column("TotalCost", TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; }

    [Column("User_id")]
    public int UserId { get; set; }

    [Column("branch_id")]
    public int BranchId { get; set; }

    public Supplier Supplier { get; set; } = null!;
    public AppUser User { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
    public ICollection<PurchaseInvoiceItem> Items { get; set; } = new List<PurchaseInvoiceItem>();
}
