using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// An item taken back without an invoice. Retail price and discount come from the counter,
/// and the acquisition cost is derived from them (FR-8.2).
/// </summary>
[Table("GeneralReturnItems")]
public class GeneralReturnItem
{
    [Key]
    [Column("GeneralReturnItemId")]
    public int Id { get; set; }

    [Column("GeneralReturnId")]
    public int GeneralReturnId { get; set; }

    [Column("ItemId")]
    public int ItemId { get; set; }

    [Column("Quantity", TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    [Column("Unit")]
    public ItemUnit Unit { get; set; }

    [Column("RetailPrice", TypeName = "decimal(18,4)")]
    public decimal RetailPrice { get; set; }

    [Column("DiscountPercent", TypeName = "decimal(9,2)")]
    public decimal DiscountPercent { get; set; }

    [Column("CostPerUnit", TypeName = "decimal(18,4)")]
    public decimal CostPerUnit { get; set; }

    /// <summary>Month/year expiry typed by the user, since no invoice carries it (FR-8.3).</summary>
    [Column("ExpiryDate")]
    public DateTime ExpiryDate { get; set; }

    public GeneralReturn GeneralReturn { get; set; } = null!;
    public Item Item { get; set; } = null!;
    public InventoryStock? Stock { get; set; }
}
