using Pharmacy.Application.Features.TradeIns;

namespace Pharmacy.Tests;

/// <summary>
/// The balance line is what the patient is paid or charged at the counter, so the sign has to mean the
/// same thing in the record, on the screen and on the slip.
/// </summary>
public sealed class TradeInBalanceTests
{
    [Fact]
    public void More_in_than_out_is_owed_to_the_patient()
    {
        var net = TradeInBalance.Net(285.00m, 160.00m);

        Assert.Equal(125.00m, net);
        Assert.True(TradeInBalance.IsDueToCustomer(net));
        Assert.Equal("مستحق للعميل", TradeInBalance.Describe(net));
    }

    [Fact]
    public void More_out_than_in_is_owed_by_the_patient()
    {
        var net = TradeInBalance.Net(90.00m, 160.00m);

        Assert.Equal(-70.00m, net);
        Assert.False(TradeInBalance.IsDueToCustomer(net));
        Assert.Equal("مستحق على العميل", TradeInBalance.Describe(net));
    }

    [Fact]
    public void An_even_exchange_settles_to_zero()
    {
        var net = TradeInBalance.Net(160.00m, 160.00m);

        Assert.Equal(0m, net);
        Assert.False(TradeInBalance.IsDueToCustomer(net));
        Assert.Equal("متعادل", TradeInBalance.Describe(net));
    }

    [Fact]
    public void The_balance_rounds_to_piastres()
    {
        Assert.Equal(0.33m, TradeInBalance.Net(10.00m, 9.666m));
    }
}
