using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Domain.Entities;

/// <summary>
/// A sellable / stockable item: a medicine, a cosmetic, a medical supply or a food product.
/// Units are described by a three-level packaging hierarchy (max -> mid -> min) where the
/// min unit is the base unit that stock is counted in.
/// </summary>
[Table("Items")]
public class Item
{
    [Key]
    [Column("Item_id")]
    public int Id { get; set; }

    /// <summary>Auto-generated internal code (FR-1.1). Unique.</summary>
    [Column("Code")]
    [MaxLength(40)]
    public string Code { get; set; } = string.Empty;

    [Column("Item_name_ar")]
    [MaxLength(250)]
    public string NameAr { get; set; } = string.Empty;

    [Column("Item_name_en")]
    [MaxLength(250)]
    public string? NameEn { get; set; }

    [Column("Barcode")]
    [MaxLength(60)]
    public string? Barcode { get; set; }

    [Column("category")]
    public ItemCategory Category { get; set; }

    [Column("subCategory")]
    public ItemSubCategory SubCategory { get; set; }

    [Column("usageMethod")]
    public UsageMethod UsageMethod { get; set; }

    [Column("origin")]
    public ItemOrigin Origin { get; set; }

    [Column("max_unit")]
    public ItemUnit MaxUnit { get; set; }

    [Column("mid_unit")]
    public ItemUnit MidUnit { get; set; }

    [Column("min_unit")]
    public ItemUnit MinUnit { get; set; }

    /// <summary>How many mid units make one max unit (e.g. 20 strips in a box).</summary>
    [Column("MaxToMid_amount")]
    public int MaxToMidAmount { get; set; }

    /// <summary>How many min units make one mid unit (e.g. 10 tablets in a strip).</summary>
    [Column("MidToMin_amount")]
    public int MidToMinAmount { get; set; }

    /// <summary>When true the item cannot be sold (FR-1.3) but stays in stock records.</summary>
    [Column("IsSellingSuspended")]
    public bool IsSellingSuspended { get; set; }

    /// <summary>When true the item cannot be added to purchase invoices (FR-1.3).</summary>
    [Column("IsPurchasingSuspended")]
    public bool IsPurchasingSuspended { get; set; }

    /// <summary>
    /// Lowest quantity, in base units, that should be on hand. The low-stock work list compares the
    /// stock on hand against it (US-11). Agreed with the team after the ERD was drawn.
    /// </summary>
    [Column("MinStockLevel")]
    public int MinStockLevel { get; set; } = 10;

    /// <summary>
    /// True for scheduled / prescription-only medicines: they cannot be sold unless a prescription
    /// record is attached to the sale line. Added by the team after the ERD was drawn.
    /// </summary>
    [Column("RequiresPrescription")]
    public bool RequiresPrescription { get; set; }

    [Column("id_comp")]
    public int? CompanyId { get; set; }

    public Company? Company { get; set; }

    public ICollection<ItemActiveIngredient> ActiveIngredients { get; set; } = new List<ItemActiveIngredient>();
    public ICollection<InventoryStock> Stocks { get; set; } = new List<InventoryStock>();
    public ICollection<PurchaseInvoiceItem> PurchaseItems { get; set; } = new List<PurchaseInvoiceItem>();
    public ICollection<SalesInvoiceItem> SalesItems { get; set; } = new List<SalesInvoiceItem>();
    public ICollection<ShortageItem> ShortageItems { get; set; } = new List<ShortageItem>();
    public ICollection<GeneralReturnItem> GeneralReturnItems { get; set; } = new List<GeneralReturnItem>();
    public ICollection<MedicationPlan> MedicationPlans { get; set; } = new List<MedicationPlan>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    /// <summary>
    /// How many base units one of <paramref name="unit"/> contains, or null when the unit is not one
    /// of this item's three packaging units. Stock is always counted in the base (min) unit, so every
    /// sale line converts through here.
    /// </summary>
    public int? GetBaseUnitFactor(ItemUnit unit)
    {
        var factors = new Dictionary<ItemUnit, int>();

        // When the same unit appears twice in the hierarchy the larger factor wins, because the
        // hierarchy is meant to be max -> mid -> min and a repeated unit means a degenerate level.
        AddFactor(factors, MinUnit, 1);
        AddFactor(factors, MidUnit, Math.Max(1, MidToMinAmount));
        AddFactor(factors, MaxUnit, Math.Max(1, MaxToMidAmount) * Math.Max(1, MidToMinAmount));

        return factors.TryGetValue(unit, out var factor) ? factor : null;
    }

    /// <summary>Converts a quantity in <paramref name="unit"/> to the item's base unit.</summary>
    public decimal ToBaseUnits(ItemUnit unit, decimal quantity)
    {
        var factor = GetBaseUnitFactor(unit)
            ?? throw new InvalidOperationException($"الوحدة {unit} غير معرّفة للصنف {Code}.");

        return quantity * factor;
    }

    /// <summary>The three units this item can be sold in.</summary>
    public IReadOnlyList<ItemUnit> SellableUnits() =>
        new[] { MaxUnit, MidUnit, MinUnit }.Distinct().ToList();

    private static void AddFactor(IDictionary<ItemUnit, int> factors, ItemUnit unit, int factor)
    {
        if (!factors.TryGetValue(unit, out var existing) || existing < factor)
        {
            factors[unit] = factor;
        }
    }
}
