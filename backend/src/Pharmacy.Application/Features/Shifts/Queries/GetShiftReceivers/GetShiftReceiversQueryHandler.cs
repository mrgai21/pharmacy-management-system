using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Shifts.Queries.GetShiftReceivers;

public sealed class GetShiftReceiversQueryHandler
    : IQueryHandler<GetShiftReceiversQuery, IReadOnlyList<ShiftReceiverDto>>
{
    private readonly IUserRepository _users;

    public GetShiftReceiversQueryHandler(IUserRepository users) => _users = users;

    public async Task<Result<IReadOnlyList<ShiftReceiverDto>>> HandleAsync(
        GetShiftReceiversQuery query,
        CancellationToken cancellationToken)
    {
        var users = await _users.ListAsync(cancellationToken);

        return users
            .Where(user => user.IsActive)
            .Select(user => new ShiftReceiverDto(user.Id, user.DisplayName, user.Role.ToArabic()))
            .ToList();
    }
}
