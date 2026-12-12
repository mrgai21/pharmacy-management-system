using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>A disease used to search the herbal monograph library (FR-9).</summary>
[Table("Diseases")]
public class Disease
{
    [Key]
    [Column("Disease_id")]
    public int Id { get; set; }

    [Column("NameEn")]
    [MaxLength(200)]
    public string NameEn { get; set; } = string.Empty;

    [Column("NameAr")]
    [MaxLength(200)]
    public string? NameAr { get; set; }

    public ICollection<DiseaseMonograph> Monographs { get; set; } = new List<DiseaseMonograph>();
}
