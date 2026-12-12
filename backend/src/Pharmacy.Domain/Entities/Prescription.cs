using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// A prescription kept on file for a scheduled medicine: which item it dispenses, which patient it
/// belongs to, the prescription image, the patient's identity card image and number, who dispensed
/// it and when, and a free-text note. Only the paths of the stored images are kept here; the bytes
/// live in file storage (see the file-storage abstraction), never in the database.
///
/// This table is an addition the team asked for after the ERD was drawn: the ERD has no
/// prescription table and no prescription flag on Items.
/// </summary>
[Table("Prescriptions")]
public class Prescription
{
    [Key]
    [Column("PrescriptionId")]
    public int Id { get; set; }

    /// <summary>The scheduled medicine this prescription dispenses.</summary>
    [Column("ItemId")]
    public int ItemId { get; set; }

    /// <summary>The patient the prescription belongs to.</summary>
    [Column("customerId")]
    public int CustomerId { get; set; }

    /// <summary>Path of the stored prescription image.</summary>
    [Column("PrescriptionImagePath")]
    [MaxLength(400)]
    public string PrescriptionImagePath { get; set; } = string.Empty;

    /// <summary>Path of the stored image of the patient's identity card.</summary>
    [Column("PatientIdCardImagePath")]
    [MaxLength(400)]
    public string? PatientIdCardImagePath { get; set; }

    /// <summary>The identity card number typed from the card.</summary>
    [Column("PatientIdCardNumber")]
    [MaxLength(60)]
    public string? PatientIdCardNumber { get; set; }

    [Column("DispensedByUserId")]
    public int DispensedByUserId { get; set; }

    [Column("DispensedAt")]
    public DateTime DispensedAt { get; set; }

    [Column("Notes")]
    [MaxLength(1000)]
    public string? Notes { get; set; }

    public Item Item { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public AppUser DispensedByUser { get; set; } = null!;
    public SalesInvoiceItem? SalesInvoiceItem { get; set; }
}
