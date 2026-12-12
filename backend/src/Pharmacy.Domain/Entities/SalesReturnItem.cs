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

    /// <summary>
    /// The money this row gave back, carrying its share of any discount on the whole invoice. Stored
    /// rather than recomputed so the receipt, the return record and the drawer always agree.
    /// </summary>
    [Column("RefundAmount", TypeName = "decimal(18,2)")]
    public decimal RefundAmount { get; set; }

    /// <summary>
    /// False when the batch had expired by the time it came back: the customer is still refunded, but
    /// the medicine does not go back on the shelf. The record keeps the difference visible.
    /// </summary>
    [Column("Restocked")]
    public bool Restocked { get; set; } = true;

    public SalesReturn SalesReturn { get; set; } = null!;
    public SalesInvoiceItem SalesInvoiceItem { get; set; } = null!;
    public InventoryStock Stock { get; set; } = null!;
}
