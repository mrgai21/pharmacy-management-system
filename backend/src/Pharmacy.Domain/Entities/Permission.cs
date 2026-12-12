using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>A named right a user can be granted (FR-5.2).</summary>
[Table("Permissions")]
public class Permission
{
    [Key]
    [Column("PermissionId")]
    public int Id { get; set; }

    /// <summary>Stable key checked by the API, e.g. "items.create".</summary>
    [Column("Key")]
    [MaxLength(120)]
    public string Key { get; set; } = string.Empty;

    [Column("Name")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public ICollection<UserPermission> Users { get; set; } = new List<UserPermission>();
}
