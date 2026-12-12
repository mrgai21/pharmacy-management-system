using Pharmacy.Application.Features.Returns;

namespace Pharmacy.Tests;

/// <summary>
/// A refund is money leaving the drawer. The customer paid the invoice total, not the sum of the line
/// nets, so a return has to carry the line's share of the invoice discount and can never pay back more
/// than the customer handed over.
/// </summary>
public sealed class RefundAllocationTests
{
    [Fact]
    public void An_invoice_discount_is_split_between_the_lines_in_proportion()
    {
        var shares = RefundAllocation.AllocateInvoiceDiscount(15m, [60m, 40m]);

        Assert.Equal([9m, 6m], shares);
    }

    [Fact]
    public void The_shares_add_up_to_the_discount_exactly_even_when_it_does_not_divide()
    {
        var shares = RefundAllocation.AllocateInvoiceDiscount(10m, [33.33m, 33.33m, 33.34m]);

        Assert.Equal(10m, shares.Sum());
        Assert.All(shares, share => Assert.Equal(share, Math.Round(share, 2)));
    }

    [Theory]
    [InlineData(1, 3)]
    [InlineData(777, 4)]
    [InlineData(12345, 7)]
    [InlineData(99999, 11)]
    public void Every_cent_of_the_discount_lands_on_a_line(int piastres, int lineCount)
    {
        var discount = piastres / 100m;
        var nets = Enumerable.Range(1, lineCount).Select(index => 10m + index * 3.33m).ToList();

        var shares = RefundAllocation.AllocateInvoiceDiscount(discount, nets);

        Assert.Equal(Math.Min(discount, nets.Sum()), shares.Sum());
        Assert.Equal(nets.Count, shares.Count);
    }

    [Fact]
    public void A_line_never_gets_more_discount_than_it_is_worth()
    {
        var shares = RefundAllocation.AllocateInvoiceDiscount(500m, [10m, 10m]);

        Assert.Equal(20m, shares.Sum());
        Assert.All(shares, share => Assert.True(share <= 10m));
    }

    [Fact]
    public void No_discount_leaves_every_line_at_its_own_amount()
    {
        Assert.Equal([0m, 0m], RefundAllocation.AllocateInvoiceDiscount(0m, [60m, 40m]));
        Assert.Equal(60m, RefundAllocation.PaidForLine(60m, 0m));
    }

    [Fact]
    public void A_line_is_worth_its_net_amount_minus_its_share()
    {
        Assert.Equal(51m, RefundAllocation.PaidForLine(60m, 9m));
        Assert.Equal(0m, RefundAllocation.PaidForLine(5m, 9m));
    }

    [Fact]
    public void A_partial_return_pays_back_its_share_of_the_line()
    {
        // 100 paid for 10 units, 4 come back: 40.
        Assert.Equal(40m, RefundAllocation.RefundForReturn(100m, 10m, 0m, 4m));
    }

    [Fact]
    public void Returning_the_rest_pays_the_rest_and_never_more()
    {
        var first = RefundAllocation.RefundForReturn(100m, 10m, 0m, 4m);
        var second = RefundAllocation.RefundForReturn(100m, 10m, 4m, 6m);

        Assert.Equal(40m, first);
        Assert.Equal(60m, second);
        Assert.Equal(100m, first + second);
    }

    [Fact]
    public void An_awkward_amount_pays_back_exactly_the_paid_amount_over_several_returns()
    {
        // 10 paid for 3 units: 3.33 back for one, then the remaining two pay the rest.
        var first = RefundAllocation.RefundForReturn(10m, 3m, 0m, 1m);
        var rest = RefundAllocation.RefundForReturn(10m, 3m, 1m, 2m);

        Assert.Equal(3.33m, first);
        Assert.Equal(6.67m, rest);
        Assert.Equal(10m, first + rest);
    }

    [Fact]
    public void A_full_return_in_one_go_pays_exactly_the_line_amount()
    {
        Assert.Equal(10m, RefundAllocation.RefundForReturn(10m, 3m, 0m, 3m));
        Assert.Equal(0.05m, RefundAllocation.RefundForReturn(0.05m, 3m, 0m, 3m));
    }

    [Fact]
    public void The_refunds_never_add_up_to_more_than_the_line_was_paid()
    {
        const decimal paid = 0.05m;
        var already = 0m;
        var total = 0m;

        for (var unit = 0; unit < 3; unit++)
        {
            var refund = RefundAllocation.RefundForReturn(paid, 3m, already, 1m);
            already += 1m;
            total += refund;
            Assert.True(total <= paid);
        }

        Assert.Equal(paid, total);
    }

    [Fact]
    public void A_line_returned_after_a_discount_refunds_the_discounted_amount_not_the_list_price()
    {
        var shares = RefundAllocation.AllocateInvoiceDiscount(15m, [60m, 40m]);
        var paidForFirstLine = RefundAllocation.PaidForLine(60m, shares[0]);

        Assert.Equal(51m, paidForFirstLine);
        Assert.Equal(51m, RefundAllocation.RefundForReturn(paidForFirstLine, 6m, 0m, 6m));
    }

    [Fact]
    public void Nothing_is_paid_back_for_an_empty_or_impossible_request()
    {
        Assert.Equal(0m, RefundAllocation.RefundForReturn(0m, 10m, 0m, 1m));
        Assert.Equal(0m, RefundAllocation.RefundForReturn(100m, 0m, 0m, 1m));
        Assert.Equal(0m, RefundAllocation.RefundForReturn(100m, 10m, 0m, 0m));
        Assert.Equal(0m, RefundAllocation.RefundForReturn(100m, 10m, 10m, 1m));
    }
}
