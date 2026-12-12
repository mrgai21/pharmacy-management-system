using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Suppliers.Queries.GetSuppliers;

public sealed class GetSuppliersQueryHandler : IQueryHandler<GetSuppliersQuery, IReadOnlyList<SupplierDto>>
{
    private readonly ISupplierRepository _suppliers;

    public GetSuppliersQueryHandler(ISupplierRepository suppliers) => _suppliers = suppliers;

    public async Task<Result<IReadOnlyList<SupplierDto>>> HandleAsync(
        GetSuppliersQuery query,
        CancellationToken cancellationToken)
    {
        var suppliers = await _suppliers.ListAsync(cancellationToken);

        return suppliers
            .Select(supplier => new SupplierDto(
                supplier.Id,
                supplier.Code,
                supplier.Name,
                supplier.Phone1,
                supplier.Address))
            .ToList();
    }
}
