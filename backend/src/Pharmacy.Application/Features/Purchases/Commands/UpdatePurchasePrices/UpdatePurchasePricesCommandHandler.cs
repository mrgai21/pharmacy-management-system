using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Purchases.Commands.UpdatePurchasePrices;

public sealed class UpdatePurchasePricesCommandHandler
    : ICommandHandler<UpdatePurchasePricesCommand, PurchaseDto>
{
    private readonly IPurchaseRepository _purchases;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePurchasePricesCommandHandler(IPurchaseRepository purchases, IUnitOfWork unitOfWork)
    {
        _purchases = purchases;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PurchaseDto>> HandleAsync(
        UpdatePurchasePricesCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Lines.Count == 0)
        {
            return Error.Validation("lines", "لا يوجد سطر لتعديل سعره.");
        }

        var invoice = await _purchases.GetForUpdateAsync(command.InvoiceId, cancellationToken);

        if (invoice is null)
        {
            return Error.NotFound("لا توجد فاتورة مشتريات بهذا الرقم.");
        }

        var errors = new Dictionary<string, List<string>>();

        for (var index = 0; index < command.Lines.Count; index++)
        {
            var input = command.Lines[index];
            var line = invoice.Items.FirstOrDefault(candidate => candidate.Id == input.LineId);

            if (line is null)
            {
                Add(errors, $"lines[{index}].lineId", "السطر لا ينتمي إلى هذه الفاتورة.");
                continue;
            }

            if (PricingPolicy.Validate(input.SellPrice) is { } error)
            {
                Add(errors, $"lines[{index}].sellPrice", error.Message);
            }
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors.ToDictionary(entry => entry.Key, entry => entry.Value.ToArray()));
        }

        foreach (var input in command.Lines)
        {
            var line = invoice.Items.First(candidate => candidate.Id == input.LineId);

            // The invoice total is cost, so changing the selling price does not touch it.
            line.SellPrice = decimal.Round(input.SellPrice, 2);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return invoice.ToDto();
    }

    private static void Add(Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list))
        {
            list = [];
            errors[key] = list;
        }

        list.Add(message);
    }
}
