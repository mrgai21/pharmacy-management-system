using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>Login account (US-01, US-02). Password is stored only as a hash.</summary>
[Table("AppUsers")]
public class AppUser
{
    [Key]
    [Column("User_id")]
    public int Id { get; set; }

    [Column("UserName")]
    [MaxLength(80)]
    public string UserName { get; set; } = string.Empty;

    [Column("PasswordHash")]
    [MaxLength(400)]
    public string PasswordHash { get; set; } = string.Empty;

    [Column("role")]
    public UserRole Role { get; set; }

    [Column("EmployeeId")]
    public int? EmployeeId { get; set; }

    /// <summary>Highest discount this user may give on a sale, as a percentage (FR-5.2).</summary>
    [Column("MaxDiscountPercent")]
    public decimal MaxDiscountPercent { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    public Employee? Employee { get; set; }
    public ICollection<UserPermission> Permissions { get; set; } = new List<UserPermission>();
    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
    public ICollection<SalesReturn> SalesReturns { get; set; } = new List<SalesReturn>();
    public ICollection<GeneralReturn> GeneralReturns { get; set; } = new List<GeneralReturn>();
    public ICollection<ShortageItem> ShortageItems { get; set; } = new List<ShortageItem>();
    public ICollection<MedicationPlan> MedicationPlans { get; set; } = new List<MedicationPlan>();
    public ICollection<Prescription> DispensedPrescriptions { get; set; } = new List<Prescription>();
}
