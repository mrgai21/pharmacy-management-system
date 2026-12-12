using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// Herbal monograph: the reference text a pharmacist reads about a herb (FR-9).
/// The field list follows the team's monograph dataset.
/// </summary>
[Table("Monographs")]
public class Monograph
{
    [Key]
    [Column("Monograph_id")]
    public int Id { get; set; }

    [Column("ScientificName")]
    [MaxLength(250)]
    public string ScientificName { get; set; } = string.Empty;

    [Column("NameAr")]
    [MaxLength(250)]
    public string? NameAr { get; set; }

    [Column("NameEn")]
    [MaxLength(250)]
    public string? NameEn { get; set; }

    [Column("ChemicalConstituents")]
    public string? ChemicalConstituents { get; set; }

    [Column("Contraindications")]
    public string? Contraindications { get; set; }

    [Column("Warnings")]
    public string? Warnings { get; set; }

    [Column("Interactions")]
    public string? Interactions { get; set; }

    [Column("FertilityPregnancyLactation")]
    public string? FertilityPregnancyLactation { get; set; }

    [Column("DrivingMachines")]
    public string? DrivingMachines { get; set; }

    [Column("UndesirableEffects")]
    public string? UndesirableEffects { get; set; }

    [Column("Overdose")]
    public string? Overdose { get; set; }

    public ICollection<DiseaseMonograph> Diseases { get; set; } = new List<DiseaseMonograph>();
}
