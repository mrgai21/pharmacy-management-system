using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Returns.Commands.CreateGeneralReturn;

public sealed class CreateGeneralReturnCommandHandler
    : ICommandHandler<CreateGeneralReturnCommand, GeneralReturnDto>
{
    private readonly IReturnRepository _returns;
    private readonly IItemRepository _items;
    private readonly IInventoryStockRepository _stocks;
    private readonly ISalesRepository _sales;
    private readonly IShiftRepository _shifts;
    private readonly IReferenceDataRepository _referenceData;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public CreateGeneralReturnCommandHandler(
        IReturnRepository returns,
        IItemRepository items,
        IInventoryStockRepository stocks,
        ISalesRepository sales,
        IShiftRepository shifts,
        IReferenceDataRepository referenceData,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _returns = returns;
        _items = items;
        _stocks = stocks;
        _sales = sales;
        _shifts = shifts;
        _referenceData = referenceData;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<GeneralReturnDto>> HandleAsync(
        CreateGeneralReturnCommand command,
        CancellationToken cancellationToken)
    {
        if (command.Lines.Count == 0)
        {
            return Error.Validation("lines", "أضف صنفاً واحداً على الأقل.");
        }

        var now = _clock.UtcNow;
        var today = now.Date;
        var userId = _currentUser.UserId ?? 0;
        var branchId = await _referenceData.GetDefaultBranchIdAsync(cancellationToken);

        if (branchId is null)
        {
            return Error.Validation("branchId", "لا يوجد فرع مفعّل لتسجيل المرتجع عليه.");
        }

        var errors = new Dictionary<string, string[]>();
        var prepared = new List<(Item Item, GeneralReturnLineInput Input, decimal BaseQuantity, decimal CostPerUnit, decimal Value)>();

        for (var index = 0; index < command.Lines.Count; index++)
        {
            var input = command.Lines[index];
            var key = $"lines[{index}]";
            var item = await _items.GetByIdAsync(input.ItemId, cancellationToken);

            if (item is null)
            {
                errors[$"{key}.itemId"] = ["الصنف غير موجود."];
                continue;
            }

            if (input.Quantity <= 0)
            {
                errors[$"{key}.quantity"] = ["الكمية يجب أن تكون أكبر من صفر."];
                continue;
            }

            if (input.RetailPrice <= 0)
            {
                errors[$"{key}.retailPrice"] = ["سعر البيع مطلوب."];
                continue;
            }

            if (input.DiscountPercent is < 0 or > 100)
            {
                errors[$"{key}.discountPercent"] = ["نسبة الخصم بين 0 و 100."];
                continue;
            }

            if (input.ExpiryDate.Date <= today)
            {
                errors[$"{key}.expiryDate"] = ["تاريخ الانتهاء مطلوب ويكون بعد اليوم — يُقرأ من العلبة."];
                continue;
            }

            var factor = item.GetBaseUnitFactor(input.Unit);

            if (factor is null or <= 0)
            {
                errors[$"{key}.unit"] = ["الوحدة غير معرّفة لهذا الصنف."];
                continue;
            }

            // FR-8: the discount on the retail price is what gives the pharmacy's acquisition cost.
            var costPerUnit = Math.Round(input.RetailPrice * (1 - input.DiscountPercent / 100m), 4);
            var value = Math.Round(input.Quantity * costPerUnit, 2);

            prepared.Add((item, input, input.Quantity * factor.Value, costPerUnit, value));
        }

        SalesInvoice? exchangeInvoice = null;

        if (command.ExchangeInvoiceId is { } exchangeId)
        {
            exchangeInvoice = await _sales.GetByIdAsync(exchangeId, cancellationToken);

            if (exchangeInvoice is null)
            {
                errors["exchangeInvoiceId"] = ["فاتورة الاستبدال غير موجودة."];
            }
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var totalValue = prepared.Sum(line => line.Value);
        var exchangeTotal = exchangeInvoice?.TotalAmount ?? 0m;
        var netBalance = Math.Round(totalValue - exchangeTotal, 2);

        var generalReturn = new GeneralReturn
        {
            Date = now,
            UserId = userId,
            ExchangeInvoiceId = exchangeInvoice?.Id,
            NetBalance = netBalance,
            Settled = command.Settled
        };

        foreach (var (item, input, baseQuantity, costPerUnit, value) in prepared)
        {
            _ = value;
            var line = new GeneralReturnItem
            {
                ItemId = item.Id,
                Unit = input.Unit,
                Quantity = input.Quantity,
                RetailPrice = input.RetailPrice,
                DiscountPercent = input.DiscountPercent,
                CostPerUnit = costPerUnit,
                ExpiryDate = input.ExpiryDate.Date
            };

            if (input.AddToStock)
            {
                var factor = item.GetBaseUnitFactor(input.Unit) ?? 1m;
                var batch = string.IsNullOrWhiteSpace(input.Batch) ? null : input.Batch.Trim();
                var expiry = input.ExpiryDate.Date;

                // Same item, same batch number and same expiry is the same shelf batch: the quantity
                // adds to it rather than a second row appearing beside it. The batch keeps the cost it
                // already carries, so an older receipt's cost per unit is not rewritten.
                var existing = await _stocks.FindBatchAsync(item.Id, branchId.Value, batch, expiry, cancellationToken);

                if (existing is not null)
                {
                    existing.Quantity += baseQuantity;
                    line.Stock = existing;
                }
                else
                {
                    var stock = new InventoryStock
                    {
                        ItemId = item.Id,
                        BranchId = branchId.Value,
                        Batch = batch,
                        ExpDate = expiry,
                        Quantity = baseQuantity,
                        CostPerBaseUnit = Math.Round(costPerUnit / factor, 4)
                    };

                    _stocks.Add(stock);
                    line.Stock = stock;
                }
            }

            generalReturn.Items.Add(line);
        }

        // Settled at the till: a positive balance is money the pharmacy hands back, a negative one is
        // money the customer pays, which goes in as a deposit.
        if (command.Settled && netBalance != 0)
        {
            var shift = await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken);

            if (shift is null)
            {
                return Error.Validation("shift", "افتح وردية أولاً: التسوية النقدية تُرد من درج الوردية الحالية.");
            }

            generalReturn.ShiftId = shift.Id;

            _shifts.AddCashDrawerTransaction(new CashDrawerTransaction
            {
                ShiftId = shift.Id,
                Type = netBalance > 0 ? CashDrawerTransactionType.Refund : CashDrawerTransactionType.Deposit,
                Amount = Math.Abs(netBalance)
            });
        }

        _returns.Add(generalReturn);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _returns.GetGeneralReturnAsync(generalReturn.Id, cancellationToken);

        return saved!.ToDto();
    }
}
