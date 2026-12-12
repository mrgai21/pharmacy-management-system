using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Suppliers.Queries.GetSupplierBalances;

public sealed class GetSupplierBalancesQueryHandler
    : IQueryHandler<GetSupplierBalancesQuery, IReadOnlyList<SupplierBalanceDto>>
{
    private readonly ISupplierRepository _suppliers;

    public GetSupplierBalancesQueryHandler(ISupplierRepository suppliers) => _suppliers = suppliers;

    public async Task<Result<IReadOnlyList<SupplierBalanceDto>>> HandleAsync(
        GetSupplierBalancesQuery query,
        CancellationToken cancellationToken)
    {
        var rows = await _suppliers.GetBalancesAsync(cancellationToken);

        return rows
            .Select(row => ToDto(row))
            .OrderByDescending(row => row.Balance)
            .ThenBy(row => row.Name)
            .ToList();
    }

    internal static SupplierBalanceDto ToDto(SupplierBalanceRow row)
    {
        var balance = SupplierBalancePolicy.Balance(row.PurchasesTotal, row.PaymentsTotal);

        return new SupplierBalanceDto(
            row.SupplierId,
            row.Code,
            row.Name,
            row.Phone,
            row.IsActive,
            row.PurchasesTotal,
            row.PaymentsTotal,
            balance,
            SupplierBalancePolicy.Status(balance),
            row.LastPaymentDate);
    }
}
