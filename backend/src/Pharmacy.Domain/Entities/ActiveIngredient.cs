using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>Active ingredient used to match alternative medicines (FR-1.3, FR-9).</summary>
[Table("ActiveIngredients")]
public class ActiveIngredient
{
    [Key]
    [Column("ActiveIngredient_id")]
    public int Id { get; set; }

    [Column("Ingredient_name")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public ICollection<ItemActiveIngredient> Items { get; set; } = new List<ItemActiveIngredient>();
}
