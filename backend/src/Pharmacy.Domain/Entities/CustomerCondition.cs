using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>A chronic condition recorded for a patient, used to decide follow-up (FR-10).</summary>
[Table("CustomerConditions")]
public class CustomerCondition
{
    [Key]
    [Column("CustomerConditionId")]
    public int Id { get; set; }

    [Column("customerId")]
    public int CustomerId { get; set; }

    [Column("ChronicCondition")]
    public ChronicCondition ChronicCondition { get; set; }

    [Column("DiagnosedDate")]
    public DateTime? DiagnosedDate { get; set; }

    [Column("notes")]
    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    public Customer Customer { get; set; } = null!;
}
