using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>One line of a sale: an item, the unit it was sold in and the price charged.</summary>
[Table("SalesInvoiceItems")]
public class SalesInvoiceItem
{
    [Key]
    [Column("sales_invoice_item_id")]
    public int Id { get; set; }

    [Column("sales_invoice_id")]
    public int SalesInvoiceId { get; set; }

    [Column("item_id")]
    public int ItemId { get; set; }

    [Column("selected_unit")]
    public ItemUnit SelectedUnit { get; set; }

    [Column("quantity", TypeName = "decimal(18,3)")]
    public decimal Quantity { get; set; }

    [Column("unit_price", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("Discount", TypeName = "decimal(18,2)")]
    public decimal Discount { get; set; }

    [Column("subtotal", TypeName = "decimal(18,2)")]
    public decimal Subtotal { get; set; }

    public SalesInvoice SalesInvoice { get; set; } = null!;
    public Item Item { get; set; } = null!;
    public ICollection<SalesInvoiceItemStock> StockAllocations { get; set; } = new List<SalesInvoiceItemStock>();
    public ICollection<SalesReturnItem> SalesReturnItems { get; set; } = new List<SalesReturnItem>();
}
