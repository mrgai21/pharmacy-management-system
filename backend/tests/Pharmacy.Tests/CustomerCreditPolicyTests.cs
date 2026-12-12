using Pharmacy.Domain.Services;

namespace Pharmacy.Tests;

/// <summary>
/// The account rules decide, at the counter, whether a patient may take medicines on credit and how much
/// of what they hand over stays in the drawer. Both are money, so the boundary cases are pinned here.
/// </summary>
public sealed class CustomerCreditPolicyTests
{
    [Fact]
    public void An_account_without_a_limit_has_no_ceiling()
    {
        Assert.Null(CustomerCreditPolicy.AvailableCredit(4_000m, CustomerCreditPolicy.NoLimit));
        Assert.Null(CustomerCreditPolicy.ValidateCharge(4_000m, CustomerCreditPolicy.NoLimit, 3_000m, "منى"));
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
