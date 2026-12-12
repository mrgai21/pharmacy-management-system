using Pharmacy.Application.Features.Suppliers;

namespace Pharmacy.Tests;

/// <summary>
/// A supplier's balance is what its completed invoices came to less what was paid: never a stored
/// number that can drift from the two things it is made of.
/// </summary>
public sealed class SupplierBalanceTests
{
    [Fact]
    public void The_balance_is_the_invoices_less_the_payments()
    {
        Assert.Equal(1250.50m, SupplierBalancePolicy.Balance(5000m, 3749.50m));
    }

    [Fact]
    public void A_supplier_paid_ahead_has_a_negative_balance()
    {
        Assert.Equal(-250m, SupplierBalancePolicy.Balance(1000m, 1250m));
        Assert.Equal("دفعة مقدمة", SupplierBalancePolicy.Status(-250m));
    }

    [Fact]
    public void A_settled_supplier_is_zero_and_not_owed()
    {
        Assert.Equal(0m, SupplierBalancePolicy.Balance(900m, 900m));
        Assert.Equal("مسدد", SupplierBalancePolicy.Status(0m));
        Assert.Equal("مستحق للمورد", SupplierBalancePolicy.Status(0.01m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(10.005)]
    public void Only_a_positive_amount_in_piastres_is_a_payment(decimal amount)
    {
        Assert.False(SupplierBalancePolicy.IsValidAmount(amount));
    }

    [Fact]
    public void A_normal_amount_is_a_payment()
    {
        Assert.True(SupplierBalancePolicy.IsValidAmount(150.75m));
    }
}
