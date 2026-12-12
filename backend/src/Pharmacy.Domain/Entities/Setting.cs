using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>Key/value system setting: pharmacy details, expiry alert period, and so on (US-03).</summary>
[Table("Settings")]
public class Setting
{
    [Key]
    [Column("Key")]
    [MaxLength(120)]
    public string Key { get; set; } = string.Empty;

    [Column("Value")]
    [MaxLength(2000)]
    public string? Value { get; set; }
}
