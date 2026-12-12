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

    /// <summary>
    /// The prescription this line was dispensed against. Required when the item is
    /// prescription-only, and a prescription can be used on one sale line only.
    /// </summary>
    [Column("PrescriptionId")]
    public int? PrescriptionId { get; set; }

    public SalesInvoice SalesInvoice { get; set; } = null!;
    public Item Item { get; set; } = null!;
    public ICollection<SalesInvoiceItemStock> StockAllocations { get; set; } = new List<SalesInvoiceItemStock>();
    public ICollection<SalesReturnItem> SalesReturnItems { get; set; } = new List<SalesReturnItem>();
    public ICollection<MedicationPlan> MedicationPlans { get; set; } = new List<MedicationPlan>();
    public Prescription? Prescription { get; set; }

    /// <summary>True when the item may only be sold against a prescription.</summary>
    public bool RequiresPrescription => Item?.RequiresPrescription ?? false;

    /// <summary>
    /// True when this line carries a prescription that belongs to the same item it dispenses.
    /// </summary>
    public bool HasValidPrescription =>
        Prescription is not null && Prescription.ItemId == ItemId;

    /// <summary>Whether the line may be dispensed at all.</summary>
    public bool IsDispensable => !RequiresPrescription || HasValidPrescription;

    /// <summary>
    /// The single place that decides whether a sale line may be dispensed. Called by the sale
    /// handler before the invoice is saved; throws when a prescription is missing or does not match.
    /// </summary>
    public void EnsureDispensable()
    {
        if (IsDispensable)
        {
            return;
        }

        throw new PrescriptionRequiredException(
            ItemId,
            Prescription is null
                ? PrescriptionRequiredReason.Missing
                : PrescriptionRequiredReason.MismatchedItem);
    }
}
