using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>Money moving in or out of the drawer during a shift (FR-6, US-16, US-17).</summary>
[Table("CashDrawerTransactions")]
public class CashDrawerTransaction
{
    [Key]
    [Column("CashDrawerTransactionId")]
    public int Id { get; set; }

    [Column("ShiftId")]
    public int ShiftId { get; set; }

    [Column("Type")]
    public CashDrawerTransactionType Type { get; set; }

    [Column("Amount", TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public Shift Shift { get; set; } = null!;
}
