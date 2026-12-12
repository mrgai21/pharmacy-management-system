using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

public sealed class StockAdjustment
{
    public int Id { get; set; }
    public int StockId { get; set; }
    public int UserId { get; set; }
    public DateTime RecordedAt { get; set; }
    [Column(TypeName = "decimal(18,3)")]
    public decimal PreviousQuantity { get; set; }
    [Column(TypeName = "decimal(18,3)")]
    public decimal CountedQuantity { get; set; }
    [MaxLength(300)]
    public string Reason { get; set; } = string.Empty;
    public InventoryStock Stock { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
