using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>One medicine the patient handed over, with the batch it went into and the price agreed for it.</summary>
[Table("TradeInItems")]
public class TradeInItem
{
    [Key]
    [Column("TradeInItemId")]
    public int Id { get; set; }

    [Column("TradeInId")]
    public int TradeInId { get; set; }

    [Column("ItemId")]
    public int ItemId { get; set; }

    [Column("Unit")]
    public ItemUnit Unit { get; set; }

    [Column("Quantity", TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    [Column("ExpDate")]
    public DateTime ExpDate { get; set; }

    [Column("Batch")]
    [MaxLength(60)]
    public string Batch { get; set; } = string.Empty;

    /// <summary>The price per unit the pharmacy agreed to take it at, which is not the shelf price.</summary>
    [Column("AgreedUnitPrice", TypeName = "decimal(18,2)")]
    public decimal AgreedUnitPrice { get; set; }

    [Column("LineTotal", TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }

    /// <summary>The batch row this line went into, so the stock can be traced back to the exchange.</summary>
    [Column("InventoryStockId")]
    public int? InventoryStockId { get; set; }

    public TradeIn TradeIn { get; set; } = null!;
    public Item Item { get; set; } = null!;
    public InventoryStock? InventoryStock { get; set; }
}
