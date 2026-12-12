using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// One chronic disease recorded for a patient, from the fixed list on the Community Pharmacy Follow
/// Up Sheet. A patient has one row per disease they have.
/// </summary>
[Table("CustomerConditions")]
public class CustomerCondition
{
    [Key]
    [Column("CustomerConditionId")]
    public int Id { get; set; }

    [Column("customerId")]
    public int CustomerId { get; set; }

    /// <summary>
    /// Kept under the ERD's column name (ChronicCondition) although the type is now the sheet's
    /// ChronicDisease list, so the database still matches the team's diagram.
    /// </summary>
    [Column("ChronicCondition")]
    public ChronicDisease ChronicDisease { get; set; }

    [Column("DiagnosedDate")]
    public DateTime? DiagnosedDate { get; set; }

    [Column("notes")]
    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    public Customer Customer { get; set; } = null!;
}
