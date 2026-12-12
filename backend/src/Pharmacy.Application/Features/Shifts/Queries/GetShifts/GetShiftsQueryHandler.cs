using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Shifts.Queries.GetShifts;

public sealed class GetShiftsQueryHandler : IQueryHandler<GetShiftsQuery, PagedResult<ShiftListItemDto>>
{
    private readonly IShiftRepository _shifts;

    public GetShiftsQueryHandler(IShiftRepository shifts) => _shifts = shifts;

    public async Task<Result<PagedResult<ShiftListItemDto>>> HandleAsync(
        GetShiftsQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);
        var page = await _shifts.SearchAsync(paging.NormalizedPage, paging.NormalizedPageSize, cancellationToken);

        return new PagedResult<ShiftListItemDto>(
            page.Items.Select(row => new ShiftListItemDto(
                row.Id,
                row.OpenedByName,
                row.OpenedAt,
                row.ClosedAt,
                row.OpeningCash,
                row.ExpectedCash,
                row.CountedCash,
                row.Difference,
                row.HandedOverToName,
                row.SalesCount,
                row.SalesTotal,
                row.ClosedAt is null)).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
