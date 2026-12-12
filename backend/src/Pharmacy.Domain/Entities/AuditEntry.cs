using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// One line of the activity log: who did what, when, and to which record. The user's name is copied
/// in on purpose, so the entry still reads correctly after an account is renamed or deactivated.
/// This table is not part of the team's ERD; it exists because the requirements ask for an audit view
/// (FR-5, "audit.view" permission) and the ERD has no table for it.
/// </summary>
[Table("AuditEntries")]
public class AuditEntry
{
    [Key]
    [Column("AuditEntryId")]
    public int Id { get; set; }

    [Column("OccurredAt")]
    public DateTime OccurredAt { get; set; }

    [Column("UserId")]
    public int? UserId { get; set; }

    [Column("UserName")]
    [MaxLength(200)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>The command that ran, e.g. CreateSaleCommand.</summary>
    [Column("Action")]
    [MaxLength(120)]
    public string Action { get; set; } = string.Empty;

    [Column("EntityType")]
    [MaxLength(120)]
    public string? EntityType { get; set; }

    [Column("EntityId")]
    [MaxLength(60)]
    public string? EntityId { get; set; }

    /// <summary>A sentence a supervisor can read without knowing the code.</summary>
    [Column("Summary")]
    [MaxLength(400)]
    public string Summary { get; set; } = string.Empty;
}
