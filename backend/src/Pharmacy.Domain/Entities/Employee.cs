using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>Staff record (US-02). An employee may or may not have a login.</summary>
[Table("Employees")]
public class Employee
{
    [Key]
    [Column("EmployeeId")]
    public int Id { get; set; }

    [Column("full_name")]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    [Column("Address")]
    [MaxLength(300)]
    public string? Address { get; set; }

    [Column("Phone")]
    [MaxLength(30)]
    public string? Phone { get; set; }

    [Column("Phone2")]
    [MaxLength(30)]
    public string? Phone2 { get; set; }

    [Column("JobTitle")]
    [MaxLength(120)]
    public string? JobTitle { get; set; }

    [Column("hire_date")]
    public DateTime? HireDate { get; set; }

    [Column("branch_id")]
    public int? BranchId { get; set; }

    public Branch? Branch { get; set; }
    public AppUser? User { get; set; }
}
