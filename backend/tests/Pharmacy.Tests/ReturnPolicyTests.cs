using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Features.Returns;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Tests;

/// <summary>
/// The return rules the pharmacy cannot bend: a cancelled invoice takes nothing back, a line cannot be
/// returned twice, and medicine from an expired batch is refunded but never resold.
/// </summary>
public sealed class ReturnPolicyTests
{
    private static readonly DateTime Today = new(2026, 12, 12);

    [Theory]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("0", 0)]
    [InlineData("-5", 0)]
    [InlineData("abc", 0)]
    [InlineData("14", 14)]
    public void The_return_window_comes_from_the_setting(string? setting, int expected)
    {
        Assert.Equal(expected, ReturnPolicy.WindowDays(setting));
    }

    [Fact]
    public void A_cancelled_invoice_takes_nothing_back()
    {
        var error = ReturnPolicy.ValidateInvoice(Today, SalesInvoiceStatus.Cancelled, 0, Today);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Conflict, error!.Type);
    }

    [Fact]
    public void A_completed_invoice_within_the_window_is_accepted()
    {
        var error = ReturnPolicy.ValidateInvoice(Today.AddDays(-3), SalesInvoiceStatus.Completed, 14, Today);

        Assert.Null(error);
    }

    [Fact]
    public void An_invoice_older_than_the_window_is_refused()
    {
        var error = ReturnPolicy.ValidateInvoice(Today.AddDays(-20), SalesInvoiceStatus.PartiallyReturned, 14, Today);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error!.Type);
        Assert.Contains("14", error.ValidationErrors!["invoiceId"][0]);
    }

    [Fact]
    public void A_window_of_zero_accepts_any_date()
    {
        Assert.Null(ReturnPolicy.ValidateInvoice(Today.AddYears(-1), SalesInvoiceStatus.Completed, 0, Today));
    }

    [Fact]
    public void A_line_cannot_come_back_twice()
    {
        var error = ReturnPolicy.ValidateLine(
            soldBaseQuantity: 20,
            alreadyReturnedBaseQuantity: 15,
            requestedBaseQuantity: 10,
            lineKey: "lines[0]");

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error!.Type);
        Assert.Contains("5", error.ValidationErrors!["lines[0].quantity"][0]);
    }

    [Fact]
    public void Returning_the_whole_remaining_quantity_is_allowed()
    {
        Assert.Null(ReturnPolicy.ValidateLine(20, 15, 5, "lines[0]"));
    }

    [Fact]
    public void A_zero_or_negative_quantity_is_refused()
    {
        Assert.NotNull(ReturnPolicy.ValidateLine(20, 0, 0, "lines[0]"));
        Assert.NotNull(ReturnPolicy.ValidateLine(20, 0, -1, "lines[0]"));
    }

    [Fact]
    public void Expired_stock_is_refunded_but_not_restocked()
    {
        Assert.False(ReturnPolicy.CanRestock(Today.AddDays(-1), Today));
        Assert.False(ReturnPolicy.CanRestock(Today, Today));
        Assert.True(ReturnPolicy.CanRestock(Today.AddDays(1), Today));
    }
}
