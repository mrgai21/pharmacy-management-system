using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Pharmacy.Domain.Services;

namespace Pharmacy.Domain.Entities;

/// <summary>A registered customer / patient (FR-4.1, US-13). Sales may reference one; patients with
/// medication plans always do.</summary>
[Table("Customers")]
public class Customer
{
    [Key]
    [Column("customer_id")]
    public int Id { get; set; }

    [Column("Code")]
    [MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Column("full_name")]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Column("Phone")]
    [MaxLength(30)]
    public string? Phone { get; set; }

    [Column("Phone2")]
    [MaxLength(30)]
    public string? Phone2 { get; set; }

    [Column("Address")]
    [MaxLength(300)]
    public string? Address { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>How far the pharmacy will let this patient's account run (آجل). New accounts have a finite default.</summary>
    [Column("CreditLimit", TypeName = "decimal(18,2)")]
    public decimal CreditLimit { get; set; } = CustomerCreditPolicy.DefaultCreditLimit;

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<CustomerCondition> Conditions { get; set; } = new List<CustomerCondition>();
    public ICollection<MedicationPlan> MedicationPlans { get; set; } = new List<MedicationPlan>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public ICollection<CustomerCreditEntry> CreditEntries { get; set; } = new List<CustomerCreditEntry>();
}
