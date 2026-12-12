using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Features.Purchases;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Tests;

/// <summary>
/// A draft is paper until it is posted, and only a draft can be posted or thrown away.
/// </summary>
public sealed class PurchaseDraftPolicyTests
{
    private static readonly DateTime Today = new(2026, 12, 12);

    private static PurchaseInvoice Draft(params DateTime[] expiries)
    {
        var invoice = new PurchaseInvoice { Status = PurchaseInvoiceStatus.Draft };

        foreach (var expiry in expiries)
        {
            invoice.Items.Add(new PurchaseInvoiceItem { ExpDate = expiry, ItemId = 1 });
        }

        return invoice;
    }

    [Fact]
    public void A_draft_with_future_batches_can_be_posted() =>
        Assert.Null(PurchaseDraftPolicy.ValidatePost(Draft(Today.AddMonths(6)), Today));

    [Fact]
    public void A_completed_invoice_cannot_be_posted_again()
    {
        var invoice = Draft(Today.AddMonths(6));
        invoice.Status = PurchaseInvoiceStatus.Completed;

        var error = PurchaseDraftPolicy.ValidatePost(invoice, Today);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Conflict, error!.Type);
    }

    [Fact]
    public void A_draft_with_no_lines_cannot_be_posted()
    {
        var error = PurchaseDraftPolicy.ValidatePost(Draft(), Today);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error!.Type);
    }

    [Fact]
    public void A_draft_with_an_expired_batch_cannot_be_posted()
    {
        var error = PurchaseDraftPolicy.ValidatePost(Draft(Today.AddMonths(1), Today), Today);

        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error!.Type);
    }

    [Fact]
    public void Only_a_draft_can_be_deleted()
    {
        Assert.Null(PurchaseDraftPolicy.ValidateDelete(PurchaseInvoiceStatus.Draft));
        Assert.NotNull(PurchaseDraftPolicy.ValidateDelete(PurchaseInvoiceStatus.Completed));
        Assert.NotNull(PurchaseDraftPolicy.ValidateDelete(PurchaseInvoiceStatus.Cancelled));
    }
}
