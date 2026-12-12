using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>A pharmacy branch. Stock, invoices and employees are all branch-scoped.</summary>
[Table("Branches")]
public class Branch
{
    [Key]
    [Column("branch_id")]
    public int Id { get; set; }

    [Column("branch_name")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Column("address")]
    [MaxLength(300)]
    public string? Address { get; set; }

    [Column("Phone")]
    [MaxLength(30)]
    public string? Phone { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; } = true;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<InventoryStock> Stocks { get; set; } = new List<InventoryStock>();
    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
}
