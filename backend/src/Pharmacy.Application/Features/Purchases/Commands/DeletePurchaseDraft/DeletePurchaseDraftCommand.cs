using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Purchases.Commands.DeletePurchaseDraft;

/// <summary>Throws away a draft invoice that was typed by mistake. Completed invoices are never deleted.</summary>
public sealed record DeletePurchaseDraftCommand(int Id) : ICommand<bool>;

public sealed class DeletePurchaseDraftCommandHandler : ICommandHandler<DeletePurchaseDraftCommand, bool>
{
    private readonly IPurchaseRepository _purchases;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePurchaseDraftCommandHandler(IPurchaseRepository purchases, IUnitOfWork unitOfWork)
    {
        _purchases = purchases;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> HandleAsync(
        DeletePurchaseDraftCommand command,
        CancellationToken cancellationToken)
    {
        var invoice = await _purchases.GetForUpdateAsync(command.Id, cancellationToken);

        if (invoice is null)
        {
            return Error.NotFound($"لا توجد فاتورة شراء بالرقم {command.Id}.");
        }

        if (PurchaseDraftPolicy.ValidateDelete(invoice.Status) is { } error)
        {
            return error;
        }

        _purchases.Remove(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
