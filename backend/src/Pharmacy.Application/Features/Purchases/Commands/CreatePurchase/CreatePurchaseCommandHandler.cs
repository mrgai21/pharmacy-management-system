using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Purchases.Commands.CreatePurchase;

public sealed class CreatePurchaseCommandHandler : ICommandHandler<CreatePurchaseCommand, PurchaseDto>
{
    private readonly IPurchaseRepository _purchases;
    private readonly ISupplierRepository _suppliers;
    private readonly IItemRepository _items;
    private readonly IInventoryStockRepository _stocks;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public CreatePurchaseCommandHandler(
        IPurchaseRepository purchases,
        ISupplierRepository suppliers,
        IItemRepository items,
        IInventoryStockRepository stocks,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _purchases = purchases;
        _suppliers = suppliers;
        _items = items;
        _stocks = stocks;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<PurchaseDto>> HandleAsync(
        CreatePurchaseCommand command,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (command.Lines.Count == 0)
        {
            errors["lines"] = ["أضف صنفاً واحداً على الأقل."];
        }

        var supplier = await _suppliers.GetByIdAsync(command.SupplierId, cancellationToken);
        if (supplier is null) errors["supplierId"] = ["المورد غير موجود."];
        else if (!supplier.IsActive) errors["supplierId"] = ["المورد موقوف ولا يمكن تسجيل فاتورة شراء جديدة له."];

        if (!await _purchases.BranchExistsAsync(command.BranchId, cancellationToken))
        {
            errors["branchId"] = ["الفرع غير موجود."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var now = _clock.UtcNow;
        var invoiceDate = command.InvoiceDate?.Date ?? now.Date;
        var subTotal = command.Lines.Sum(line => line.Quantity * line.CostUnit);

        foreach (var (field, messages) in PurchaseInvoiceTotals.Validate(
                     subTotal,
                     command.Discount,
                     command.Expenses,
                     command.Tax))
        {
            errors[field] = messages;
        }

        var invoice = new PurchaseInvoice
        {
            SupplierId = command.SupplierId,
            UserId = _currentUser.UserId ?? 0,
            BranchId = command.BranchId,
            InvoiceDate = invoiceDate,
            SupplierInvoiceNo = string.IsNullOrWhiteSpace(command.SupplierInvoiceNo)
                ? await _purchases.NextInvoiceNumberAsync(invoiceDate, cancellationToken)
                : command.SupplierInvoiceNo.Trim(),
            Status = command.SaveAsDraft ? PurchaseInvoiceStatus.Draft : PurchaseInvoiceStatus.Completed,
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim()
        };

        var lineErrors = new Dictionary<string, string[]>();

        for (var index = 0; index < command.Lines.Count; index++)
        {
            var line = command.Lines[index];
            var key = $"lines[{index}]";
            var item = await _items.GetByIdAsync(line.ItemId, cancellationToken);

            if (item is null)
            {
                lineErrors[$"{key}.itemId"] = ["الصنف غير موجود."];
                continue;
            }

            if (line.Quantity <= 0)
            {
                lineErrors[$"{key}.quantity"] = ["الكمية يجب أن تكون أكبر من صفر."];
                continue;
            }

            if (line.CostUnit < 0 || line.SellPrice < 0)
            {
                lineErrors[$"{key}.costUnit"] = ["السعر لا يكون بالسالب."];
                continue;
            }

            if (line.BonusQuantity < 0)
            {
                lineErrors[$"{key}.bonusQuantity"] = ["الكمية البونص لا تكون بالسالب."];
                continue;
            }

            if (line.ExpDate.Date <= invoiceDate)
            {
                lineErrors[$"{key}.expDate"] = ["تاريخ الانتهاء يجب أن يكون بعد تاريخ الفاتورة."];
                continue;
            }

            var factor = item.GetBaseUnitFactor(line.Unit);

            if (factor is null or <= 0)
            {
                lineErrors[$"{key}.unit"] = ["الوحدة غير معرّفة لهذا الصنف."];
                continue;
            }

            var baseQuantity = PurchaseInvoiceTotals.StockedBaseQuantity(
                line.Quantity,
                line.BonusQuantity,
                factor.Value);

            var purchaseLine = new PurchaseInvoiceItem
            {
                ItemId = item.Id,
                UnitUsed = line.Unit,
                Quantity = line.Quantity,
                CostUnit = line.CostUnit,
                SellPrice = line.SellPrice,
                TotalCost = line.Quantity * line.CostUnit,
                BonusQuantity = line.BonusQuantity,
                Batch = string.IsNullOrWhiteSpace(line.Batch) ? null : line.Batch.Trim(),
                ExpDate = line.ExpDate.Date
            };

            invoice.Items.Add(purchaseLine);

            // A draft is only paper: nothing reaches the shelf until it is posted.
            if (command.SaveAsDraft)
            {
                continue;
            }

            _stocks.Add(new InventoryStock
            {
                ItemId = item.Id,
                BranchId = command.BranchId,
                PurchaseInvoiceItem = purchaseLine,
                Batch = purchaseLine.Batch,
                ExpDate = purchaseLine.ExpDate,
                Quantity = baseQuantity,
                CostPerBaseUnit = line.CostUnit / factor.Value
            });
        }

        if (lineErrors.Count > 0)
        {
            return Error.Validation(lineErrors);
        }

        var totals = PurchaseInvoiceTotals.Calculate(
            invoice.Items.Sum(line => line.TotalCost),
            command.Discount,
            command.Expenses,
            command.Tax);

        invoice.SubTotal = totals.SubTotal;
        invoice.Discount = totals.Discount;
        invoice.Expenses = totals.Expenses;
        invoice.Tax = totals.Tax;
        invoice.TotalCost = totals.Total;

        _purchases.Add(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _purchases.GetByIdAsync(invoice.Id, cancellationToken);

        return saved!.ToDto();
    }
}
