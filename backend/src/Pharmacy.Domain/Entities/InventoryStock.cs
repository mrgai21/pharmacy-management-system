using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// A batch of an item in a branch: the unit of stock the system actually counts.
/// Quantity is always in the item's base (min) unit. A batch comes either from a purchase
/// invoice line or from a general return of an item the customer brought back.
/// </summary>
[Table("InventoryStocks")]
public class InventoryStock
{
    [Key]
    [Column("InventoryStockId")]
    public int Id { get; set; }

    [Column("ItemId")]
    public int ItemId { get; set; }

    [Column("branch_id")]
    public int BranchId { get; set; }

    [Column("PurchaseInvoiceItemId")]
    public int? PurchaseInvoiceItemId { get; set; }

    [Column("GeneralReturnItemId")]
    public int? GeneralReturnItemId { get; set; }

    [Column("batch")]
    [MaxLength(60)]
    public string? Batch { get; set; }

    [Column("Exp_date")]
    public DateTime ExpDate { get; set; }

    [Column("Quantity", TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    [Column("CostPerBaseUnit", TypeName = "decimal(18,4)")]
    public decimal CostPerBaseUnit { get; set; }

    public Item Item { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
    public PurchaseInvoiceItem? PurchaseInvoiceItem { get; set; }
    public GeneralReturnItem? GeneralReturnItem { get; set; }
    public ICollection<SalesInvoiceItemStock> SalesAllocations { get; set; } = new List<SalesInvoiceItemStock>();
    public ICollection<SalesReturnItem> SalesReturnItems { get; set; } = new List<SalesReturnItem>();
}
