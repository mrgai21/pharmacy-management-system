using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Suppliers.Queries.FindSuppliers;

public sealed record FindSuppliersQuery(string? Search, int Page, int PageSize) : IQuery<PagedResult<SupplierDto>>;

public sealed class FindSuppliersQueryHandler(ISupplierRepository suppliers) : IQueryHandler<FindSuppliersQuery, PagedResult<SupplierDto>>
{
    public async Task<Result<PagedResult<SupplierDto>>> HandleAsync(FindSuppliersQuery query, CancellationToken ct)
    {
        var page = new PageRequest(query.Page, query.PageSize);
        var rows = await suppliers.SearchAsync(query.Search?.Trim(), page.NormalizedPage, page.NormalizedPageSize, ct);
        return new PagedResult<SupplierDto>(rows.Items.Select(row => row.ToDto()).ToList(), rows.Page, rows.PageSize, rows.TotalCount);
    }
}
