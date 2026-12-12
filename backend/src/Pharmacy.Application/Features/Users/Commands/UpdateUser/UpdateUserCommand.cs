using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Users;
using Pharmacy.Application.Mappings;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Users.Commands.UpdateUser;

/// <summary>
/// Edits a staff account: the person's details, the role, the discount ceiling, the rights, and whether
/// the login still works. The last active administrator cannot be switched off.
/// </summary>
public sealed record UpdateUserCommand(
    int Id,
    string FullName,
    string? Phone,
    string? JobTitle,
    UserRole Role,
    int? BranchId,
    decimal MaxDiscountPercent,
    bool IsActive,
    IReadOnlyList<string> PermissionKeys) : ICommand<UserListItemDto>;

public sealed class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, UserListItemDto>
{
    private readonly IUserRepository _users;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(
        IUserRepository users,
        IReferenceDataRepository referenceData,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _referenceData = referenceData;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<UserListItemDto>> HandleAsync(
        UpdateUserCommand command,
        CancellationToken cancellationToken)
    {
        var user = await _users.FindWithPermissionsAsync(command.Id, cancellationToken);

        if (user is null)
        {
            return Error.NotFound($"لا يوجد مستخدم بالرقم {command.Id}.");
        }

        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(command.FullName))
        {
            errors["fullName"] = ["اسم الموظف مطلوب."];
        }

        if (UserAccountPolicy.DiscountProblem(command.MaxDiscountPercent) is { } discountProblem)
        {
            errors["maxDiscountPercent"] = [discountProblem];
        }

        if (!Enum.IsDefined(command.Role))
        {
            errors["role"] = ["الدور غير معروف."];
        }

        if (command.BranchId is { } branchId && !await _referenceData.BranchExistsAsync(branchId, cancellationToken))
        {
            errors["branchId"] = ["الفرع غير موجود."];
        }

        var catalog = await _users.GetPermissionCatalogAsync(cancellationToken);
        var unknown = UserAccountPolicy.UnknownPermissions(
            command.PermissionKeys,
            catalog.Select(permission => permission.Key).ToList());

        if (unknown.Count > 0)
        {
            errors["permissionKeys"] = [$"صلاحيات غير معروفة: {string.Join("، ", unknown)}."];
        }

        var staysActiveAdministrator = command.IsActive && command.Role == UserRole.Administrator;

        if (staysActiveAdministrator == false)
        {
            var others = await _users.CountOtherActiveAdministratorsAsync(user.Id, cancellationToken);

            if (UserAccountPolicy.LeavesNoAdministrator(others, staysActiveAdministrator))
            {
                errors["isActive"] = ["لا يمكن إيقاف آخر مدير نظام أو تغيير دوره؛ عيّن مديراً آخر أولاً."];
            }
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        user.Role = command.Role;
        user.MaxDiscountPercent = command.MaxDiscountPercent;
        user.IsActive = command.IsActive;

        if (user.Employee is { } employee)
        {
            employee.FullName = command.FullName.Trim();
            employee.Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim();
            employee.JobTitle = string.IsNullOrWhiteSpace(command.JobTitle) ? null : command.JobTitle.Trim();
            employee.BranchId = command.BranchId;
        }

        await _users.SetPermissionsAsync(user, command.PermissionKeys, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _users.FindWithPermissionsAsync(user.Id, cancellationToken);

        return saved!.ToDto();
    }
}
