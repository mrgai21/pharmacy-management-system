using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Users;
using Pharmacy.Application.Mappings;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Users.Commands.CreateUser;

/// <summary>
/// A new staff account: the person, the login, the role, the discount ceiling and the rights. The
/// pharmacy types the password once and hands it to the employee.
/// </summary>
public sealed record CreateUserCommand(
    string UserName,
    string Password,
    string FullName,
    string? Phone,
    string? JobTitle,
    UserRole Role,
    int? BranchId,
    decimal MaxDiscountPercent,
    IReadOnlyList<string> PermissionKeys) : ICommand<UserListItemDto>;

public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, UserListItemDto>
{
    private readonly IUserRepository _users;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public CreateUserCommandHandler(
        IUserRepository users,
        IReferenceDataRepository referenceData,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _users = users;
        _referenceData = referenceData;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<UserListItemDto>> HandleAsync(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (!UserAccountPolicy.IsValidUserName(command.UserName))
        {
            errors["userName"] =
            [
                $"اسم الدخول من {UserAccountPolicy.MinUserNameLength} إلى {UserAccountPolicy.MaxUserNameLength} حرفاً، بحروف وأرقام و . _ - فقط."
            ];
        }
        else if (await _users.UserNameExistsAsync(command.UserName.Trim(), null, cancellationToken))
        {
            errors["userName"] = ["اسم الدخول مستخدم بالفعل، اختر اسماً آخر."];
        }

        if (UserAccountPolicy.PasswordProblem(command.Password) is { } passwordProblem)
        {
            errors["password"] = [passwordProblem];
        }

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

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var employee = new Employee
        {
            FullName = command.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim(),
            JobTitle = string.IsNullOrWhiteSpace(command.JobTitle) ? null : command.JobTitle.Trim(),
            BranchId = command.BranchId,
            HireDate = _clock.UtcNow.Date
        };

        var user = new AppUser
        {
            UserName = command.UserName.Trim(),
            PasswordHash = _passwordHasher.Hash(command.Password),
            Role = command.Role,
            Employee = employee,
            MaxDiscountPercent = command.MaxDiscountPercent,
            IsActive = true
        };

        await _users.SetPermissionsAsync(user, command.PermissionKeys, cancellationToken);
        await _users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _users.FindWithPermissionsAsync(user.Id, cancellationToken);

        return saved!.ToDto();
    }
}
