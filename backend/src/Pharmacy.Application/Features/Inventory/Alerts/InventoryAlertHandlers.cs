using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Inventory.Alerts;

public sealed record GetInventoryAlertsQuery(bool UnreadOnly, int Page, int PageSize) : IQuery<PagedResult<InventoryAlertDto>>;
public sealed record GetReorderSuggestionsQuery : IQuery<IReadOnlyList<ReorderSuggestionDto>>;
public sealed record MarkInventoryAlertReadCommand(int Id) : ICommand<InventoryAlertReadResult>;
public sealed record InventoryAlertReadResult(int Id);

public sealed class GetInventoryAlertsQueryHandler(IInventoryAlertRepository alerts, ICurrentUser user)
    : IQueryHandler<GetInventoryAlertsQuery, PagedResult<InventoryAlertDto>>
{
    public async Task<Result<PagedResult<InventoryAlertDto>>> HandleAsync(GetInventoryAlertsQuery query, CancellationToken ct)
    {
        if (user.UserId is not { } id) return Error.Unauthorized("سجّل الدخول لعرض التنبيهات.");
        var pager = new PageRequest(query.Page, query.PageSize);
        return await alerts.ListAsync(id, query.UnreadOnly, pager.NormalizedPage, pager.NormalizedPageSize, ct);
    }
}

public sealed class GetReorderSuggestionsQueryHandler(IInventoryAlertRepository alerts, IDateTimeProvider clock)
    : IQueryHandler<GetReorderSuggestionsQuery, IReadOnlyList<ReorderSuggestionDto>>
{
    public async Task<Result<IReadOnlyList<ReorderSuggestionDto>>> HandleAsync(GetReorderSuggestionsQuery query, CancellationToken ct) =>
        Result<IReadOnlyList<ReorderSuggestionDto>>.Success(await alerts.GetReorderSuggestionsAsync(clock.UtcNow.Date, ct));
}

public sealed class MarkInventoryAlertReadCommandHandler(IInventoryAlertRepository alerts, ICurrentUser user, IDateTimeProvider clock)
    : ICommandHandler<MarkInventoryAlertReadCommand, InventoryAlertReadResult>
{
    public async Task<Result<InventoryAlertReadResult>> HandleAsync(MarkInventoryAlertReadCommand command, CancellationToken ct)
    {
        if (user.UserId is not { } id) return Error.Unauthorized("سجّل الدخول لتحديث التنبيه.");
        return await alerts.MarkReadAsync(command.Id, id, clock.UtcNow, ct)
            ? new InventoryAlertReadResult(command.Id)
            : Error.NotFound("التنبيه غير موجود.");
    }
}
