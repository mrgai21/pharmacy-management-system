using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Reports;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Reports.Queries.GetDebtReport;

public sealed class GetDebtReportQueryHandler : IQueryHandler<GetDebtReportQuery, DebtReportDto>
{
    private readonly ICustomerCreditRepository _credit;

    public GetDebtReportQueryHandler(ICustomerCreditRepository credit) => _credit = credit;

    public async Task<Result<DebtReportDto>> HandleAsync(
        GetDebtReportQuery query,
        CancellationToken cancellationToken)
    {
        var rows = await _credit.GetDebtsAsync(cancellationToken);

        var customers = rows
            .Select(row =>
            {
                var available = CustomerCreditPolicy.AvailableCredit(row.Balance, row.CreditLimit);

                return new CustomerDebtDto(
                    row.CustomerId,
                    row.Code,
                    row.FullName,
                    row.Phone,
                    decimal.Round(row.Balance, 2),
                    row.CreditLimit,
                    available,
                    available is < 0,
                    row.LastEntryDate);
            })
            .OrderByDescending(row => row.Balance)
            .ToList();

        var overLimit = customers.Where(customer => customer.OverLimit).ToList();

        return new DebtReportDto(
            decimal.Round(customers.Sum(customer => customer.Balance), 2),
            customers.Count,
            overLimit.Count,
            decimal.Round(overLimit.Sum(customer => customer.Balance), 2),
            customers);
    }
}
