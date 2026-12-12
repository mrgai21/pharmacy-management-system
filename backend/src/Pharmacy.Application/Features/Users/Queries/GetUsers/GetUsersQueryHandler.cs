using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, IReadOnlyList<UserListItemDto>>
{
    private readonly IUserRepository _users;

    public GetUsersQueryHandler(IUserRepository users) => _users = users;

    public async Task<Result<IReadOnlyList<UserListItemDto>>> HandleAsync(
        GetUsersQuery query,
        CancellationToken cancellationToken)
    {
        var users = await _users.ListAsync(cancellationToken);

        return users
            .Select(user => new UserListItemDto(
                user.Id,
                user.UserName,
                user.DisplayName,
                user.Phone,
                user.Role.ToString(),
                user.Role.ToArabic(),
                user.JobTitle,
                user.BranchName,
                user.BranchId,
                user.MaxDiscountPercent,
                user.IsActive,
                user.PermissionKeys))
            .ToList();
    }
}
