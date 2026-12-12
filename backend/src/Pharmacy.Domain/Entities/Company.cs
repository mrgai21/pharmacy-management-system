using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>Manufacturer / brand that an item belongs to (ERD table: Company).</summary>
[Table("Companies")]
public class Company
{
    [Key]
    [Column("Id_comp")]
    public int Id { get; set; }

    [Column("Name")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Item> Items { get; set; } = new List<Item>();
}
