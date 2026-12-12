using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>Join table between an item and its active ingredients (ERD: ItemActiveIngredient).</summary>
[Table("ItemActiveIngredients")]
public class ItemActiveIngredient
{
    [Column("ItemId")]
    public int ItemId { get; set; }

    [Column("ActiveIngredient_id")]
    public int ActiveIngredientId { get; set; }

    public Item Item { get; set; } = null!;
    public ActiveIngredient ActiveIngredient { get; set; } = null!;
}
