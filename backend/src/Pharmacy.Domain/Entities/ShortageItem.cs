using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>An item a customer asked for but the pharmacy did not have (FR-3.2 shortage list).</summary>
[Table("ShortageItems")]
public class ShortageItem
{
    [Key]
    [Column("ShortageItemId")]
    public int Id { get; set; }

    [Column("ItemId")]
    public int ItemId { get; set; }

    [Column("Date")]
    public DateTime Date { get; set; }

    [Column("UserId")]
    public int UserId { get; set; }

    [Column("Notes")]
    [MaxLength(500)]
    public string? Notes { get; set; }

    public Item Item { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
