using Pharmacy.Domain.Services;

namespace Pharmacy.Tests;

/// <summary>
/// The account rules decide, at the counter, whether a patient may take medicines on credit and how much
/// of what they hand over stays in the drawer. Both are money, so the boundary cases are pinned here.
/// </summary>
public sealed class CustomerCreditPolicyTests
{
    [Fact]
    public void A_new_patient_has_a_finite_default()
    {
        var customer = new Pharmacy.Domain.Entities.Customer();
        Assert.Equal(5_000m, customer.CreditLimit);
        Assert.Equal(1_000m, CustomerCreditPolicy.AvailableCredit(4_000m, customer.CreditLimit));
        Assert.NotNull(CustomerCreditPolicy.ValidateCharge(4_000m, customer.CreditLimit, 1_000.01m, "منى"));
    }

    [Fact]
    public void A_zero_or_negative_limit_does_not_allow_credit()
    {
        Assert.False(CustomerCreditPolicy.IsValidLimit(0m));
        Assert.False(CustomerCreditPolicy.IsValidLimit(-1m));
        Assert.False(CustomerCreditPolicy.IsValidLimit(0.001m));
        Assert.True(CustomerCreditPolicy.IsValidLimit(0.01m));
        Assert.NotNull(CustomerCreditPolicy.ValidateCharge(-100m, 0m, 1m, "منى"));
        Assert.NotNull(CustomerCreditPolicy.ValidateCharge(0m, -1m, 1m, "منى"));
    }

    [Fact]
    public void A_charge_inside_the_limit_is_allowed()
    {
        Assert.Null(CustomerCreditPolicy.ValidateCharge(200m, 1_000m, 300m, "منى"));
    }

    [Fact]
    public void A_charge_that_lands_exactly_on_the_limit_is_allowed()
    {
        Assert.Null(CustomerCreditPolicy.ValidateCharge(700m, 1_000m, 300m, "منى"));
    }

    [Fact]
    public void A_charge_past_the_limit_is_refused_and_says_what_is_left()
    {
        var error = CustomerCreditPolicy.ValidateCharge(700m, 1_000m, 400m, "منى");

        Assert.NotNull(error);
        Assert.Contains("300.00", error);
        Assert.Contains("400.00", error);
        Assert.Contains("منى", error);
    }

    [Fact]
    public void The_available_amount_is_the_limit_minus_what_is_already_owed()
    {
        Assert.Equal(250m, CustomerCreditPolicy.AvailableCredit(750m, 1_000m));
        Assert.Equal(-50m, CustomerCreditPolicy.AvailableCredit(1_050m, 1_000m));
    }

    [Fact]
    public void Paying_nothing_puts_the_whole_invoice_on_the_account()
    {
        var (paid, onAccount) = CustomerCreditPolicy.SplitPayment(240m, null);

        Assert.Equal(0m, paid);
        Assert.Equal(240m, onAccount);
    }

    [Fact]
    public void Paying_part_leaves_the_rest_on_the_account()
    {
        var (paid, onAccount) = CustomerCreditPolicy.SplitPayment(240m, 100m);

        Assert.Equal(100m, paid);
        Assert.Equal(140m, onAccount);
    }

    [Fact]
    public void Paying_the_whole_invoice_leaves_nothing_on_the_account()
    {
        var (paid, onAccount) = CustomerCreditPolicy.SplitPayment(240m, 240m);

        Assert.Equal(240m, paid);
        Assert.Equal(0m, onAccount);
    }

    [Fact]
    public void Paying_more_than_the_invoice_is_only_counted_up_to_the_invoice()
    {
        var (paid, onAccount) = CustomerCreditPolicy.SplitPayment(240m, 300m);

        Assert.Equal(240m, paid);
        Assert.Equal(0m, onAccount);
    }

    [Fact]
    public void A_negative_amount_paid_is_treated_as_nothing_paid()
    {
        var (paid, onAccount) = CustomerCreditPolicy.SplitPayment(240m, -50m);

        Assert.Equal(0m, paid);
        Assert.Equal(240m, onAccount);
    }

    [Fact]
    public void A_payment_has_to_be_a_real_amount()
    {
        Assert.NotNull(CustomerCreditPolicy.ValidatePayment(0m, 500m));
        Assert.NotNull(CustomerCreditPolicy.ValidatePayment(-10m, 500m));
    }

    [Fact]
    public void A_payment_cannot_be_more_than_the_patient_owes()
    {
        Assert.NotNull(CustomerCreditPolicy.ValidatePayment(600m, 500m));
        Assert.Null(CustomerCreditPolicy.ValidatePayment(500m, 500m));
        Assert.Null(CustomerCreditPolicy.ValidatePayment(120m, 500m));
    }
}
