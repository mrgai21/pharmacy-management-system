using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Users.Commands.ResetUserPassword;

/// <summary>Sets a new password for a staff account, for the moment an employee forgets theirs.</summary>
public sealed record ResetUserPasswordCommand(int Id, string NewPassword) : ICommand<bool>;

public sealed class ResetUserPasswordCommandHandler : ICommandHandler<ResetUserPasswordCommand, bool>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public ResetUserPasswordCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> HandleAsync(
        ResetUserPasswordCommand command,
        CancellationToken cancellationToken)
    {
        if (UserAccountPolicy.PasswordProblem(command.NewPassword) is { } passwordProblem)
        {
            return Error.Validation(new Dictionary<string, string[]> { ["newPassword"] = [passwordProblem] });
        }

        var user = await _users.FindByIdAsync(command.Id, cancellationToken);

        if (user is null)
        {
            return Error.NotFound($"لا يوجد مستخدم بالرقم {command.Id}.");
        }

        user.PasswordHash = _passwordHasher.Hash(command.NewPassword);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
