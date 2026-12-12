using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>Grant of a permission to a user (ERD: UserPermission).</summary>
[Table("UserPermissions")]
public class UserPermission
{
    [Column("UserId")]
    public int UserId { get; set; }

    [Column("PermissionId")]
    public int PermissionId { get; set; }

    public AppUser User { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}
