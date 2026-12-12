using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// One line of a purchase invoice, and the batch it brings in: batch number and expiry date
/// live here, and each line creates one <see cref="InventoryStock"/> row when the invoice is confirmed.
/// </summary>
[Table("PurchaseInvoiceItems")]
public class PurchaseInvoiceItem
{
    [Key]
    [Column("purchase_invoice_item_id")]
    public int Id { get; set; }

    [Column("purchase_invoice_id")]
    public int PurchaseInvoiceId { get; set; }

    [Column("item_id")]
    public int ItemId { get; set; }

    [Column("UnitUsed")]
    public ItemUnit UnitUsed { get; set; }

    /// <summary>Quantity in <see cref="UnitUsed"/>, before the bonus.</summary>
    [Column("quantity", TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    /// <summary>Free units the supplier adds (FR-2.2 "bonus quantities").</summary>
    [Column("BonusQuantity", TypeName = "decimal(18,3)")]
    public decimal BonusQuantity { get; set; }

    [Column("cost_unit", TypeName = "decimal(18,4)")]
    public decimal CostUnit { get; set; }

    [Column("Discount_percentage", TypeName = "decimal(9,2)")]
    public decimal DiscountPercentage { get; set; }

    [Column("SellPrice", TypeName = "decimal(18,4)")]
    public decimal SellPrice { get; set; }

    [Column("Total_cost", TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; }

    [Column("batch")]
    [MaxLength(60)]
    public string? Batch { get; set; }

    [Column("Exp_date")]
    public DateTime ExpDate { get; set; }

    public PurchaseInvoice PurchaseInvoice { get; set; } = null!;
    public Item Item { get; set; } = null!;
    public ICollection<InventoryStock> Stocks { get; set; } = new List<InventoryStock>();
}
