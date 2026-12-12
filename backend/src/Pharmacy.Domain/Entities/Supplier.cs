using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>A supplier the pharmacy buys from (US-12).</summary>
[Table("Suppliers")]
public class Supplier
{
    [Key]
    [Column("supplier_id")]
    public int Id { get; set; }

    [Column("Code")]
    [MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Column("supplier_name")]
    [MaxLength(250)]
    public string Name { get; set; } = string.Empty;

    [Column("branchCode")]
    [MaxLength(40)]
    public string? BranchCode { get; set; }

    [Column("Phone 1")]
    [MaxLength(30)]
    public string? Phone1 { get; set; }

    [Column("Phone 2")]
    [MaxLength(30)]
    public string? Phone2 { get; set; }

    [Column("Address")]
    [MaxLength(300)]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
    public ICollection<SupplierPayment> Payments { get; set; } = new List<SupplierPayment>();
}
