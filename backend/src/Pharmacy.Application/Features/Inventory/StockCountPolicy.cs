namespace Pharmacy.Application.Features.Inventory;

public static class StockCountPolicy
{
    public static bool IsValidCount(decimal quantity) =>
        quantity is >= 0 and <= 999_999_999_999_999.999m && decimal.Round(quantity, 3) == quantity;
}
