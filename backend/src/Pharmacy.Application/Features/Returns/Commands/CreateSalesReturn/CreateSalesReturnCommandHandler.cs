using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Returns.Commands.CreateSalesReturn;

public sealed class CreateSalesReturnCommandHandler
    : ICommandHandler<CreateSalesReturnCommand, SalesReturnDto>
{
    private readonly IReturnRepository _returns;
    private readonly ICustomerCreditRepository _credit;
    private readonly IShiftRepository _shifts;
    private readonly IReferenceDataRepository _referenceData;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public CreateSalesReturnCommandHandler(
        IReturnRepository returns,
        ICustomerCreditRepository credit,
        IShiftRepository shifts,
        IReferenceDataRepository referenceData,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _returns = returns;
        _credit = credit;
        _shifts = shifts;
        _referenceData = referenceData;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<SalesReturnDto>> HandleAsync(
        CreateSalesReturnCommand command,
        CancellationToken cancellationToken)
    {
        var invoice = await _returns.GetInvoiceForReturnAsync(command.InvoiceId, cancellationToken);

        if (invoice is null)
        {
            return Error.NotFound($"لا توجد فاتورة بالرقم {command.InvoiceId}.");
        }

        var now = _clock.UtcNow;
        var today = now.Date;
        var windowDays = ReturnPolicy.WindowDays(
            await _referenceData.GetSettingAsync(ReturnPolicy.WindowSettingKey, cancellationToken));

        if (ReturnPolicy.ValidateInvoice(invoice.InvoiceDate, invoice.Status, windowDays, today) is { } invoiceError)
        {
            return invoiceError;
        }

        if (command.Lines.Count == 0)
        {
            return Error.Validation("lines", "اختر سطراً واحداً على الأقل للإرجاع.");
        }

        var userId = _currentUser.UserId ?? 0;
        var shift = await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken);

        if (shift is null)
        {
            return Error.Validation("shift", "افتح وردية أولاً لتسجيل المرتجع؛ أي رد نقدي يخرج من درج الوردية الحالية.");
        }

        if (command.Lines.Select(line => line.SalesInvoiceItemId).Distinct().Count() != command.Lines.Count)
        {
            return Error.Validation("lines", "لا يمكن إرجاع نفس سطر الفاتورة أكثر من مرة في طلب واحد.");
        }

        var alreadyReturned = await _returns.GetReturnedQuantitiesAsync(invoice.Id, cancellationToken);
        var errors = new Dictionary<string, string[]>();
        var prepared = new List<(SalesInvoiceItem Line, decimal Quantity, decimal BaseQuantity, decimal Refund, bool Restock)>();

        for (var index = 0; index < command.Lines.Count; index++)
        {
            var input = command.Lines[index];
            var key = $"lines[{index}]";
            var line = invoice.Items.FirstOrDefault(item => item.Id == input.SalesInvoiceItemId);

            if (line is null)
            {
                errors[$"{key}.salesInvoiceItemId"] = ["السطر غير موجود في هذه الفاتورة."];
                continue;
            }

            var factor = line.Item.GetBaseUnitFactor(line.SelectedUnit) ?? 1m;
            var requestedBase = input.Quantity * factor;
            var returnedBase = alreadyReturned.GetValueOrDefault(line.Id);

            if (ReturnPolicy.ValidateLine(line.Quantity * factor, returnedBase, requestedBase, key) is { } lineError)
            {
                errors = Merge(errors, lineError);
                continue;
            }

            // The price the customer paid for one unit, after the line's own discount.
            var refundPerUnit = line.Quantity <= 0 ? 0m : line.Subtotal / line.Quantity;

            prepared.Add((
                line,
                input.Quantity,
                requestedBase,
                Math.Round(refundPerUnit * input.Quantity, 2),
                input.Restock));
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var total = prepared.Sum(line => line.Refund);
        var cashRefund = invoice.PaymentType == PaymentType.Cash ? total : 0m;
        var debtReduction = 0m;
        if (invoice.PaymentType == PaymentType.Credit)
        {
            if (invoice.CustomerId is not { } customerId)
            {
                return Error.Conflict("الفاتورة الآجلة غير مرتبطة بحساب عميل. راجع مسؤول النظام.");
            }

            var balance = await _credit.GetBalanceAsync(customerId, cancellationToken);
            (debtReduction, cashRefund) = ReturnPolicy.SettleCreditReturn(total, balance);
        }

        var salesReturn = new SalesReturn
        {
            OriginalInvoiceId = invoice.Id,
            Date = now,
            UserId = userId,
            ShiftId = shift.Id,
            RefundAmount = total,
            DebtReduction = debtReduction,
            CashRefund = cashRefund
        };

        foreach (var (line, quantity, baseQuantity, refund, restock) in prepared)
        {
            _ = refund;
            var remaining = baseQuantity;

            // Put the quantity back into the batches it came out of, latest expiry first, so what goes
            // back on the shelf is the stock the pharmacy would sell last.
            foreach (var allocation in line.StockAllocations.OrderByDescending(allocation => allocation.InventoryStock.ExpDate))
            {
                if (remaining <= 0)
                {
                    break;
                }

                var take = Math.Min(allocation.DedicatedQuantity, remaining);

                if (take <= 0)
                {
                    continue;
                }

                remaining -= take;

                var canRestock = restock && ReturnPolicy.CanRestock(allocation.InventoryStock.ExpDate, today);

                if (canRestock)
                {
                    allocation.InventoryStock.Quantity += take;
                }

                salesReturn.Items.Add(new SalesReturnItem
                {
                    SalesInvoiceItemId = line.Id,
                    StockId = allocation.InventoryStockId,
                    Quantity = take,
                    Restocked = canRestock
                });
            }
        }

        _returns.Add(salesReturn);

        if (cashRefund > 0)
        {
            _shifts.AddCashDrawerTransaction(new CashDrawerTransaction
            {
                ShiftId = shift.Id,
                Type = CashDrawerTransactionType.Refund,
                Amount = cashRefund
            });
        }

        if (debtReduction > 0 && invoice.CustomerId is { } creditCustomerId)
        {
            _credit.Add(new CustomerCreditEntry
            {
                CustomerId = creditCustomerId,
                EntryDate = now,
                Type = CustomerCreditEntryType.Return,
                Amount = -debtReduction,
                Reference = invoice.InvoiceNo,
                SalesInvoiceId = invoice.Id,
                SalesReturn = salesReturn,
                ShiftId = shift.Id,
                UserId = userId,
                Note = $"مرتجع من الفاتورة {invoice.InvoiceNo}",
                CreatedAt = now
            });
        }

        var returnedNow = salesReturn.Items
            .GroupBy(item => item.SalesInvoiceItemId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Quantity));

        var fullyReturned = invoice.Items.All(line =>
        {
            var factor = line.Item.GetBaseUnitFactor(line.SelectedUnit) ?? 1m;
            var soldBase = line.Quantity * factor;
            var returnedBase = alreadyReturned.GetValueOrDefault(line.Id) + returnedNow.GetValueOrDefault(line.Id);
            return returnedBase >= soldBase;
        });

        invoice.Status = fullyReturned ? SalesInvoiceStatus.Returned : SalesInvoiceStatus.PartiallyReturned;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _returns.GetSalesReturnAsync(salesReturn.Id, cancellationToken);

        return saved!.ToDto();
    }

    private static Dictionary<string, string[]> Merge(Dictionary<string, string[]> errors, Error error)
    {
        foreach (var (field, messages) in error.ValidationErrors ?? new Dictionary<string, string[]>())
        {
            errors[field] = messages;
        }

        return errors;
    }
}
