using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// Which batch a sold quantity came out of, and how much of it. This is what makes
/// expiry-first (FEFO) selling and per-batch returns traceable.
/// </summary>
[Table("SalesInvoiceItemStocks")]
public class SalesInvoiceItemStock
{
    [Column("sales_invoice_item_id")]
    public int SalesInvoiceItemId { get; set; }

    [Column("inventory_stock_id")]
    public int InventoryStockId { get; set; }

    [Column("DedicatedQuantity", TypeName = "decimal(18,3)")]
    public decimal DedicatedQuantity { get; set; }

    public SalesInvoiceItem SalesInvoiceItem { get; set; } = null!;
    public InventoryStock InventoryStock { get; set; } = null!;
}
