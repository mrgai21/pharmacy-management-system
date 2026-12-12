using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Users;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Users.Queries.GetUserFormOptions;

/// <summary>The lists the staff form needs: roles, every permission the pharmacy can grant, and branches.</summary>
public sealed record GetUserFormOptionsQuery : IQuery<UserFormOptionsDto>;

public sealed class GetUserFormOptionsQueryHandler : IQueryHandler<GetUserFormOptionsQuery, UserFormOptionsDto>
{
    private readonly IUserRepository _users;
    private readonly IReferenceDataRepository _referenceData;

    public GetUserFormOptionsQueryHandler(IUserRepository users, IReferenceDataRepository referenceData)
    {
        _users = users;
        _referenceData = referenceData;
    }

    public async Task<Result<UserFormOptionsDto>> HandleAsync(
        GetUserFormOptionsQuery query,
        CancellationToken cancellationToken)
    {
        var permissions = await _users.GetPermissionCatalogAsync(cancellationToken);
        var branches = await _referenceData.GetBranchesAsync(cancellationToken);

        return new UserFormOptionsDto(
            UserRoleExtensions.Options()
                .Select(option => new RoleChoiceDto(option.Code, option.Label))
                .ToList(),
            permissions.Select(permission => new PermissionOptionDto(permission.Key, permission.Name)).ToList(),
            branches.Select(branch => new BranchChoiceDto(branch.Id, branch.Name)).ToList());
    }
}
