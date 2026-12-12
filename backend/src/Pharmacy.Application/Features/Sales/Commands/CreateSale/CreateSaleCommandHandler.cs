using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Sales.Commands.CreateSale;

public sealed class CreateSaleCommandHandler : ICommandHandler<CreateSaleCommand, SaleDto>
{
    private const int MaxLines = 100;

    private readonly ISalesRepository _sales;
    private readonly IShiftRepository _shifts;
    private readonly IItemRepository _items;
    private readonly IInventoryStockRepository _stock;
    private readonly IPrescriptionRepository _prescriptions;
    private readonly IUserRepository _users;
    private readonly ICustomerRepository _customers;
    private readonly ICustomerCreditRepository _credit;
    private readonly IReferenceDataRepository _referenceData;
    private readonly ISettingsRepository _settings;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public CreateSaleCommandHandler(
        ISalesRepository sales,
        IShiftRepository shifts,
        IItemRepository items,
        IInventoryStockRepository stock,
        IPrescriptionRepository prescriptions,
        IUserRepository users,
        ICustomerRepository customers,
        ICustomerCreditRepository credit,
        IReferenceDataRepository referenceData,
        ISettingsRepository settings,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IDateTimeProvider clock)
    {
        _sales = sales;
        _shifts = shifts;
        _items = items;
        _stock = stock;
        _prescriptions = prescriptions;
        _users = users;
        _customers = customers;
        _credit = credit;
        _referenceData = referenceData;
        _settings = settings;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Result<SaleDto>> HandleAsync(CreateSaleCommand command, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لإتمام عملية بيع.");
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

        if (command.Lines.Count == 0)
        {
            return Error.Validation("lines", "أضف صنفاً واحداً على الأقل إلى الفاتورة.");
        }

        if (command.Lines.Count > MaxLines)
        {
            return Error.Validation("lines", $"الفاتورة تحتوي على أكثر من {MaxLines} سطر.");
        }

        var errors = new Dictionary<string, string[]>();
        var now = _clock.UtcNow;

        var branchId = user.Employee?.BranchId
            ?? await _referenceData.GetDefaultBranchIdAsync(cancellationToken)
            ?? 0;

        if (branchId == 0)
        {
            return Error.Validation("branch", "لا يوجد فرع مسجل لإتمام البيع.");
        }

        if (command.CustomerId is { } customerId &&
            !await _referenceData.CustomerExistsAsync(customerId, cancellationToken))
        {
            errors["customerId"] = ["العميل غير موجود."];
        }

        // Batches are loaded once per item and decremented in memory as lines consume them, so two
        // lines for the same item cannot both claim the same stock.
        var batchesByItem = new Dictionary<int, List<InventoryStock>>();
        var prepared = new List<PreparedLine>();
        var grossTotal = 0m;
        var discountTotal = command.InvoiceDiscount;

        for (var index = 0; index < command.Lines.Count; index++)
        {
            var line = command.Lines[index];
            var field = $"lines[{index}]";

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

            var gross = line.Quantity * line.UnitPrice;

            if (line.Discount < 0 || line.Discount > gross)
            {
                errors[$"{field}.discount"] = ["خصم السطر غير صالح."];
                continue;
            }

            Prescription? prescription = null;

            if (item.RequiresPrescription)
            {
                if (line.PrescriptionId is not { } prescriptionId)
                {
                    var missing = PrescriptionPolicy.ValidateLine(item, null, index);
                    errors[$"{field}.prescriptionId"] = FirstMessage(missing);
                    continue;
                }

                prescription = await _prescriptions.GetByIdAsync(prescriptionId, cancellationToken);

                if (prescription is null)
                {
                    errors[$"{field}.prescriptionId"] = ["الروشتة غير موجودة."];
                    continue;
                }

                var policyError = PrescriptionPolicy.ValidateLine(item, prescription, index);

                if (policyError is not null)
                {
                    errors[$"{field}.prescriptionId"] = FirstMessage(policyError);
                    continue;
                }

                if (await _sales.IsPrescriptionUsedAsync(prescription.Id, cancellationToken))
                {
                    errors[$"{field}.prescriptionId"] = ["هذه الروشتة مرتبطة بعملية بيع أخرى."];
                    continue;
                }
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

            var net = gross - line.Discount;
            grossTotal += gross;
            discountTotal += line.Discount;

            prepared.Add(new PreparedLine(item, line, factor.Value, baseQuantity, gross, net, prescription, allocation));
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var discountError = DiscountPolicy.Validate(grossTotal, discountTotal, user.MaxDiscountPercent);

        if (discountError is not null)
        {
            return discountError;
        }

        if (command.PaymentType == PaymentType.Credit && command.CustomerId is null)
        {
            return Error.Validation("customerId", "البيع الآجل يتطلب تحديد العميل.");
        }

        var total = grossTotal - discountTotal;
        decimal? paidAmount = null;
        decimal? change = null;
        decimal? onAccount = null;
        Customer? creditCustomer = null;

        if (command.PaymentType == PaymentType.Cash)
        {
            if (command.PaidAmount is not { } paid || paid < total)
            {
                return Error.Validation("paidAmount", "المبلغ المدفوع أقل من إجمالي الفاتورة.");
            }

            paidAmount = paid;
            change = paid - total;
        }
        else if (command.PaymentType == PaymentType.Credit)
        {
            // The account sale: what the patient does not pay now is charged to their account, and the
            // agreed limit decides whether that is allowed at all.
            creditCustomer = await _customers.GetWithConditionsAsync(command.CustomerId!.Value, cancellationToken);

            if (creditCustomer is null)
            {
                return Error.Validation("customerId", "العميل غير موجود.");
            }

            if (!creditCustomer.IsActive)
            {
                return Error.Validation("customerId", $"حساب {creditCustomer.FullName} غير نشط، لا يمكن البيع عليه آجل.");
            }

            var split = CustomerCreditPolicy.SplitPayment(total, command.PaidAmount);
            var balance = await _credit.GetBalanceAsync(creditCustomer.Id, cancellationToken);

            if (CustomerCreditPolicy.ValidateCharge(balance, creditCustomer.CreditLimit, split.OnAccount, creditCustomer.FullName) is { } limitError)
            {
                return Error.Validation("customerId", limitError);
            }

            paidAmount = split.Paid;
            onAccount = split.OnAccount;

            if (command.PaidAmount is { } handed && handed > total)
            {
                change = decimal.Round(handed - total, 2);
            }
        }

        var invoice = new SalesInvoice
        {
            InvoiceNo = await _sales.NextInvoiceNumberAsync(now, cancellationToken),
            InvoiceDate = now,
            CustomerId = command.CustomerId,
            TotalAmount = total,
            Discount = discountTotal,
            PaymentType = command.PaymentType,
            Status = SalesInvoiceStatus.Completed,
            ShiftId = shift.Id,
            UserId = userId,
            BranchId = branchId
        };

        foreach (var line in prepared)
        {
            var saleItem = new SalesInvoiceItem
            {
                ItemId = line.Item.Id,
                SelectedUnit = line.Input.Unit,
                Quantity = line.Input.Quantity,
                UnitPrice = line.Input.UnitPrice,
                Discount = line.Input.Discount,
                Subtotal = line.Net,
                PrescriptionId = line.Prescription?.Id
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

        if (command.PaymentType == PaymentType.Cash)
        {
            _shifts.AddCashDrawerTransaction(new CashDrawerTransaction
            {
                ShiftId = shift.Id,
                Type = CashDrawerTransactionType.Sale,
                Amount = total
            });
        }
        else if (command.PaymentType == PaymentType.Credit)
        {
            // A part payment taken at the counter is money in the drawer even though the sale is on account.
            if (paidAmount is > 0)
            {
                _shifts.AddCashDrawerTransaction(new CashDrawerTransaction
                {
                    ShiftId = shift.Id,
                    Type = CashDrawerTransactionType.Sale,
                    Amount = paidAmount.Value
                });
            }

            if (onAccount is > 0)
            {
                _credit.Add(new CustomerCreditEntry
                {
                    CustomerId = creditCustomer!.Id,
                    EntryDate = now,
                    Type = CustomerCreditEntryType.Invoice,
                    Amount = onAccount.Value,
                    Reference = invoice.InvoiceNo,
                    SalesInvoice = invoice,
                    ShiftId = shift.Id,
                    UserId = userId,
                    CreatedAt = now
                });
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _sales.GetByIdAsync(invoice.Id, cancellationToken);
        var details = await _settings.GetAllAsync(cancellationToken);

        return saved!.ToDto(paidAmount, change, details, onAccount);
    }

    private static string[] FirstMessage(Common.Errors.Error? error) =>
        error?.ValidationErrors?.Values.FirstOrDefault() ?? [error?.Message ?? "الروشتة غير صالحة."];

    private sealed record PreparedLine(
        Item Item,
        SaleLineInput Input,
        int Factor,
        decimal BaseQuantity,
        decimal Gross,
        decimal Net,
        Prescription? Prescription,
        AllocationOutcome Allocation);
}
