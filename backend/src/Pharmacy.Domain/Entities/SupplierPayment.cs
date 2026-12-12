using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// Money paid to a supplier against what the pharmacy owes it (US-12). The balance of a supplier is
/// what its completed invoices came to, less what was paid.
/// </summary>
[Table("SupplierPayments")]
public class SupplierPayment
{
    [Key]
    [Column("supplier_payment_id")]
    public int Id { get; set; }

    [Column("supplier_id")]
    public int SupplierId { get; set; }

    [Column("PaymentDate")]
    public DateTime PaymentDate { get; set; }

    [Column("Amount", TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Column("Method")]
    public SupplierPaymentMethod Method { get; set; }

    /// <summary>Cheque or transfer number, for reconciliation.</summary>
    [Column("Reference")]
    [MaxLength(80)]
    public string? Reference { get; set; }

    [Column("notes")]
    [MaxLength(500)]
    public string? Notes { get; set; }

    [Column("User_id")]
    public int UserId { get; set; }

    public Supplier Supplier { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
