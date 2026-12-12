using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Prescriptions.Queries.GetPrescriptions;

public sealed class GetPrescriptionsQueryHandler
    : IQueryHandler<GetPrescriptionsQuery, PagedResult<PrescriptionListItemDto>>
{
    private readonly IPrescriptionRepository _prescriptions;

    public GetPrescriptionsQueryHandler(IPrescriptionRepository prescriptions) => _prescriptions = prescriptions;

    public async Task<Result<PagedResult<PrescriptionListItemDto>>> HandleAsync(
        GetPrescriptionsQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var page = await _prescriptions.SearchAsync(
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            paging.NormalizedPage,
            paging.NormalizedPageSize,
            cancellationToken);

        return new PagedResult<PrescriptionListItemDto>(
            page.Items.Select(row => new PrescriptionListItemDto(
                row.Id,
                row.ItemNameAr,
                row.CustomerName,
                row.CustomerPhone,
                row.DispensedAt,
                row.DispensedByName,
                row.Notes,
                row.IsAttachedToSale)).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
