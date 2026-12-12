using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.TradeIns.Commands.CreateTradeIn;

public sealed class CreateTradeInCommandHandler : ICommandHandler<CreateTradeInCommand, TradeInDto>
{
    private readonly ITradeInRepository _tradeIns;
    private readonly ISalesRepository _sales;
    private readonly IShiftRepository _shifts;
    private readonly IItemRepository _items;
    private readonly IInventoryStockRepository _stock;
    private readonly IUserRepository _users;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public CreateTradeInCommandHandler(
        ITradeInRepository tradeIns,
        ISalesRepository sales,
        IShiftRepository shifts,
        IItemRepository items,
        IInventoryStockRepository stock,
        IUserRepository users,
        IReferenceDataRepository referenceData,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IDateTimeProvider clock)
    {
        _tradeIns = tradeIns;
        _sales = sales;
        _shifts = shifts;
        _items = items;
        _stock = stock;
        _users = users;
        _referenceData = referenceData;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Result<TradeInDto>> HandleAsync(
        CreateTradeInCommand command,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لإتمام عملية استبدال.");
        }

        var user = await _users.FindByIdAsync(userId, cancellationToken);

        if (user is null || !user.IsActive)
        {
            return Error.Unauthorized("حساب المستخدم غير متاح.");
        }

        var shift = await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken);

        if (shift is null)
        {
            return Error.Validation("shift", "لا توجد وردية مفتوحة. افتح وردية أولاً ثم أعد المحاولة.");
        }

        if (command.Incoming.Count == 0 && command.Outgoing.Count == 0)
        {
            return Error.Validation("lines", "أضف سطراً واحداً على الأقل في أي من الجدولين.");
        }

        var branchId = user.Employee?.BranchId
            ?? await _referenceData.GetDefaultBranchIdAsync(cancellationToken)
            ?? 0;

        if (branchId == 0)
        {
            return Error.Validation("branch", "لا يوجد فرع مسجل لإتمام الاستبدال.");
        }

        var errors = new Dictionary<string, string[]>();
        var now = _clock.UtcNow;

        if (command.CustomerId is { } customerId &&
            !await _referenceData.CustomerExistsAsync(customerId, cancellationToken))
        {
            errors["customerId"] = ["العميل غير موجود."];
        }

        // ---------------------------------------------------------------- what the patient brings in

        var incomingTotal = 0m;
        var incoming = new List<(Item Item, TradeInIncomingInput Input, int Factor, decimal LineTotal)>();

        for (var index = 0; index < command.Incoming.Count; index++)
        {
            var line = command.Incoming[index];
            var field = $"incoming[{index}]";
            var item = await _items.GetByIdAsync(line.ItemId, cancellationToken);

            if (item is null)
            {
                errors[$"{field}.itemId"] = ["الصنف غير موجود."];
                continue;
            }

            var factor = item.GetBaseUnitFactor(line.Unit);

            if (factor is null)
            {
                errors[$"{field}.unit"] = [$"الوحدة المختارة غير معرّفة للصنف {item.NameAr}."];
                continue;
            }

            if (line.Quantity <= 0)
            {
                errors[$"{field}.quantity"] = ["الكمية يجب أن تكون أكبر من صفر."];
                continue;
            }

            if (line.AgreedUnitPrice <= 0)
            {
                errors[$"{field}.agreedUnitPrice"] = ["السعر المتفق عليه يجب أن يكون أكبر من صفر."];
                continue;
            }

            if (line.ExpDate.Date <= now.Date)
            {
                errors[$"{field}.expDate"] = ["الصلاحية منتهية أو اليوم؛ لا يُستلم دواء منتهي."];
                continue;
            }

            var lineTotal = decimal.Round(line.Quantity * line.AgreedUnitPrice, 2);
            incomingTotal += lineTotal;
            incoming.Add((item, line, factor.Value, lineTotal));
        }

        // ---------------------------------------------------------------- what the patient takes out

        var outgoingTotal = 0m;
        var batchesByItem = new Dictionary<int, List<InventoryStock>>();
        var outgoing = new List<(Item Item, TradeInOutgoingInput Input, decimal Net, AllocationOutcome Allocation)>();

        for (var index = 0; index < command.Outgoing.Count; index++)
        {
            var line = command.Outgoing[index];
            var field = $"outgoing[{index}]";
            var item = await _items.GetByIdAsync(line.ItemId, cancellationToken);

            if (item is null)
            {
                errors[$"{field}.itemId"] = ["الصنف غير موجود."];
                continue;
            }

            var factor = item.GetBaseUnitFactor(line.Unit);

            if (factor is null)
            {
                errors[$"{field}.unit"] = [$"الوحدة المختارة غير معرّفة للصنف {item.NameAr}."];
                continue;
            }

            if (line.Quantity <= 0)
            {
                errors[$"{field}.quantity"] = ["الكمية يجب أن تكون أكبر من صفر."];
                continue;
            }

            if (line.UnitPrice <= 0)
            {
                errors[$"{field}.unitPrice"] = ["سعر الوحدة يجب أن يكون أكبر من صفر."];
                continue;
            }

            if (!batchesByItem.TryGetValue(item.Id, out var batches))
            {
                batches = (await _stock.GetSellableBatchesAsync(item.Id, branchId, now, cancellationToken)).ToList();
                batchesByItem[item.Id] = batches;
            }

            var baseQuantity = line.Quantity * factor.Value;
            var allocation = FirstExpiryFirstOutAllocator.Allocate(batches, baseQuantity, now);

            if (!allocation.IsSatisfied)
            {
                errors[$"{field}.quantity"] =
                [
                    $"الكمية المتاحة من {item.NameAr} هي {allocation.Available:0.###} {item.MinUnit.ToArabic()} فقط، والمطلوب {baseQuantity:0.###}."
                ];
                continue;
            }

            foreach (var taken in allocation.Allocations)
            {
                var batch = batches.First(candidate => candidate.Id == taken.InventoryStockId);
                batch.Quantity -= taken.Quantity;
            }

            var net = decimal.Round(line.Quantity * line.UnitPrice, 2);
            outgoingTotal += net;
            outgoing.Add((item, line, net, allocation));
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var netAmount = TradeInBalance.Net(incomingTotal, outgoingTotal);

        // ---------------------------------------------------------------- write both sides together

        var tradeIn = new TradeIn
        {
            CustomerId = command.CustomerId,
            UserId = userId,
            BranchId = branchId,
            ShiftId = shift.Id,
            Date = now,
            IncomingTotal = decimal.Round(incomingTotal, 2),
            OutgoingTotal = decimal.Round(outgoingTotal, 2),
            NetAmount = netAmount,
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim()
        };

        foreach (var line in incoming)
        {
            var batch = string.IsNullOrWhiteSpace(line.Input.Batch)
                ? $"TRD-{now:yyMMddHHmmss}"
                : line.Input.Batch.Trim();

            var stock = await _stock.FindBatchAsync(
                line.Item.Id,
                branchId,
                batch,
                line.Input.ExpDate.Date,
                cancellationToken);

            if (stock is null)
            {
                stock = new InventoryStock
                {
                    ItemId = line.Item.Id,
                    BranchId = branchId,
                    Batch = batch,
                    ExpDate = line.Input.ExpDate.Date,
                    Quantity = line.Input.Quantity * line.Factor,
                    CostPerBaseUnit = decimal.Round(line.Input.AgreedUnitPrice / line.Factor, 4)
                };

                _stock.Add(stock);
            }
            else
            {
                // Same item, batch number and expiry: the quantity joins the batch that is already there.
                stock.Quantity += line.Input.Quantity * line.Factor;
            }

            tradeIn.Items.Add(new TradeInItem
            {
                ItemId = line.Item.Id,
                Unit = line.Input.Unit,
                Quantity = line.Input.Quantity,
                ExpDate = line.Input.ExpDate.Date,
                Batch = batch,
                AgreedUnitPrice = line.Input.AgreedUnitPrice,
                LineTotal = line.LineTotal,
                InventoryStock = stock
            });
        }

        if (outgoing.Count > 0)
        {
            var invoice = new SalesInvoice
            {
                InvoiceNo = await _sales.NextInvoiceNumberAsync(now, cancellationToken),
                InvoiceDate = now,
                CustomerId = command.CustomerId,
                TotalAmount = decimal.Round(outgoingTotal, 2),
                Discount = 0,
                PaymentType = PaymentType.Cash,
                Status = SalesInvoiceStatus.Completed,
                ShiftId = shift.Id,
                UserId = userId,
                BranchId = branchId
            };

            foreach (var line in outgoing)
            {
                var saleItem = new SalesInvoiceItem
                {
                    ItemId = line.Item.Id,
                    SelectedUnit = line.Input.Unit,
                    Quantity = line.Input.Quantity,
                    UnitPrice = line.Input.UnitPrice,
                    Discount = 0,
                    Subtotal = line.Net
                };

                foreach (var allocation in line.Allocation.Allocations)
                {
                    saleItem.StockAllocations.Add(new SalesInvoiceItemStock
                    {
                        InventoryStockId = allocation.InventoryStockId,
                        DedicatedQuantity = allocation.Quantity
                    });
                }

                invoice.Items.Add(saleItem);
            }

            _sales.Add(invoice);
            tradeIn.SalesInvoice = invoice;
        }

        _tradeIns.Add(tradeIn);

        // One SaveChanges: the batches in, the batches out and the invoice either all land or none do.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _tradeIns.GetByIdAsync(tradeIn.Id, cancellationToken);

        return saved!.ToDto();
    }
}
