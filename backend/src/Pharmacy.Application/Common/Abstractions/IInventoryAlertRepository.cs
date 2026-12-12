using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Common.Abstractions;

public interface IInventoryAlertRepository
{
    Task RefreshAsync(DateTime now, int expiryDays, CancellationToken cancellationToken);
    Task<PagedResult<InventoryAlertDto>> ListAsync(int userId, bool unreadOnly, int page, int pageSize, CancellationToken cancellationToken);
    Task<bool> MarkReadAsync(int alertId, int userId, DateTime now, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReorderSuggestionDto>> GetReorderSuggestionsAsync(DateTime today, CancellationToken cancellationToken);
}
