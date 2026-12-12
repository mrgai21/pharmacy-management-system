using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

public enum InventoryAlertKind { LowStock, NearExpiry, Expired }

public sealed class InventoryAlert
{
    public int Id { get; set; }
    [MaxLength(100)]
    public string ConditionKey { get; set; } = string.Empty;
    public InventoryAlertKind Kind { get; set; }
    public int ItemId { get; set; }
    public int BranchId { get; set; }
    public int? StockId { get; set; }
    [Column(TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }
    public int? MinimumQuantity { get; set; }
    [MaxLength(60)]
    public string? Batch { get; set; }
    public DateTime? Expiry { get; set; }
    public DateTime RaisedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public Item Item { get; set; } = null!;
    public Branch Branch { get; set; } = null!;
    public ICollection<InventoryAlertRead> Reads { get; set; } = new List<InventoryAlertRead>();
}

public sealed class InventoryAlertRead
{
    public int AlertId { get; set; }
    public int UserId { get; set; }
    public DateTime ReadAt { get; set; }
    public InventoryAlert Alert { get; set; } = null!;
}
