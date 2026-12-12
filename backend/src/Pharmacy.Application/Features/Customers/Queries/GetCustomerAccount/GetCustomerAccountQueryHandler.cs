using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Application.Mappings;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Customers.Queries.GetCustomerAccount;

public sealed class GetCustomerAccountQueryHandler : IQueryHandler<GetCustomerAccountQuery, CustomerAccountDto>
{
    private readonly ICustomerRepository _customers;
    private readonly ICustomerCreditRepository _credit;

    public GetCustomerAccountQueryHandler(ICustomerRepository customers, ICustomerCreditRepository credit)
    {
        _customers = customers;
        _credit = credit;
    }

    public async Task<Result<CustomerAccountDto>> HandleAsync(
        GetCustomerAccountQuery query,
        CancellationToken cancellationToken)
    {
        var customer = await _customers.GetWithConditionsAsync(query.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound($"لا يوجد عميل بالرقم {query.CustomerId}.");
        }

        var from = query.From?.Date;
        var to = query.To?.Date;

        if (from is { } start && to is { } end && end < start)
        {
            return Error.Validation("to", "تاريخ النهاية قبل تاريخ البداية.");
        }

        // The range covers the whole of the last day, so a payment taken this afternoon is on today's
        // statement and not only on tomorrow's.
        var toExclusive = to?.AddDays(1);

        var balance = await _credit.GetBalanceAsync(customer.Id, cancellationToken);
        var opening = from is { } openingFrom
            ? await _credit.GetBalanceBeforeAsync(customer.Id, openingFrom, cancellationToken)
            : 0m;

        var entries = await _credit.GetEntriesAsync(customer.Id, from, toExclusive, cancellationToken);

        var running = opening;
        var rows = new List<CustomerCreditEntryDto>(entries.Count);

        foreach (var entry in entries)
        {
            running += entry.Amount;

            rows.Add(new CustomerCreditEntryDto(
                entry.Id,
                entry.EntryDate,
                entry.Type,
                entry.Type.ToArabic(),
                entry.Reference,
                entry.Amount,
                decimal.Round(running, 2),
                entry.Note,
                entry.User?.Employee?.FullName ?? entry.User?.UserName ?? string.Empty));
        }

        var charges = decimal.Round(entries.Where(entry => entry.Amount > 0).Sum(entry => entry.Amount), 2);
        var payments = decimal.Round(-entries.Where(entry => entry.Amount < 0).Sum(entry => entry.Amount), 2);

        return new CustomerAccountDto(
            customer.Id,
            customer.Code,
            customer.FullName,
            customer.Phone,
            customer.IsActive,
            customer.CreditLimit,
            CustomerCreditPolicy.AvailableCredit(balance, customer.CreditLimit),
            decimal.Round(balance, 2),
            decimal.Round(opening, 2),
            charges,
            payments,
            from,
            to,
            rows);
    }
}
