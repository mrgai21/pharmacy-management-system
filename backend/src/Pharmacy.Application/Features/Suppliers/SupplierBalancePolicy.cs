namespace Pharmacy.Application.Features.Suppliers;

/// <summary>
/// What the pharmacy owes a supplier: the completed invoices, less the payments made. A negative
/// balance is money the pharmacy has already paid ahead, so the next invoices are covered by it.
/// </summary>
public static class SupplierBalancePolicy
{
    public static decimal Balance(decimal purchases, decimal payments) =>
        Math.Round(purchases - payments, 2);

    public static string Status(decimal balance) => balance switch
    {
        > 0m => "مستحق للمورد",
        < 0m => "دفعة مقدمة",
        _ => "مسدد"
    };

    public static bool IsValidAmount(decimal amount) => amount > 0m && decimal.Round(amount, 2) == amount;
}
