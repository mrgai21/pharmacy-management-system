using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Inventory.Alerts;

public static class InventoryAlertPolicy
{
    public static decimal ReorderToMinimum(decimal sellableQuantity, int minimum) =>
        Math.Max(0m, minimum - sellableQuantity);

    public static InventoryAlertKind? ClassifyExpiry(decimal quantity, DateTime expiry, DateTime today, int days) =>
        quantity <= 0 ? null : expiry.Date < today.Date ? InventoryAlertKind.Expired
            : expiry.Date <= today.Date.AddDays(days) ? InventoryAlertKind.NearExpiry : null;
}
