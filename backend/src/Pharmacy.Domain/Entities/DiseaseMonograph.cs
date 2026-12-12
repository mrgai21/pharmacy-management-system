using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// Link between a disease and a herb that helps it, with the dose and method of use
/// recorded for that pairing (FR-9.2).
/// </summary>
[Table("DiseaseMonographs")]
public class DiseaseMonograph
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("DiseaseId")]
    public int DiseaseId { get; set; }

    [Column("MonographId")]
    public int MonographId { get; set; }

    [Column("Dose")]
    [MaxLength(500)]
    public string? Dose { get; set; }

    [Column("MethodOfUse")]
    [MaxLength(500)]
    public string? MethodOfUse { get; set; }

    public Disease Disease { get; set; } = null!;
    public Monograph Monograph { get; set; } = null!;
}
