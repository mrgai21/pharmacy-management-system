using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Purchases;

/// <summary>One line of a purchase invoice as the receiving screen sends it.</summary>
public sealed record PurchaseLineInput(
    int ItemId,
    ItemUnit Unit,
    decimal Quantity,
    decimal CostUnit,
    decimal SellPrice,
    decimal BonusQuantity,
    string? Batch,
    DateTime ExpDate);
