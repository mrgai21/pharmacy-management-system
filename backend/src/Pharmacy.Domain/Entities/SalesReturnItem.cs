using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>A returned quantity of one sales line, put back into a named batch.</summary>
[Table("SalesReturnItems")]
public class SalesReturnItem
{
    [Column("SalesReturnItemId")]
    public int Id { get; set; }

    [Column("SalesReturnId")]
    public int SalesReturnId { get; set; }

    [Column("SalesInvoiceItemId")]
    public int SalesInvoiceItemId { get; set; }

    [Column("StockId")]
    public int StockId { get; set; }

    [Column("Quantity", TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    public SalesReturn SalesReturn { get; set; } = null!;
    public SalesInvoiceItem SalesInvoiceItem { get; set; } = null!;
    public InventoryStock Stock { get; set; } = null!;
}
