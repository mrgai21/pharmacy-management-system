using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Auth.Commands.Login;

/// <summary>
/// Verifies a username and password and issues a JWT.
/// Wrong username, wrong password and a deactivated account all return the same message, so the
/// response cannot be used to discover which usernames exist.
/// </summary>
public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _tokenService;

    public LoginCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtTokenService tokenService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<Result<LoginResponse>> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.UserName) || string.IsNullOrWhiteSpace(command.Password))
        {
            return Error.Validation(
                new Dictionary<string, string[]>
                {
                    ["userName"] = string.IsNullOrWhiteSpace(command.UserName) ? ["اسم المستخدم مطلوب."] : [],
                    ["password"] = string.IsNullOrWhiteSpace(command.Password) ? ["كلمة المرور مطلوبة."] : []
                });
        }

        var user = await _users.FindByUserNameAsync(command.UserName.Trim(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            return Error.Unauthorized("اسم المستخدم أو كلمة المرور غير صحيحة.");
        }

        if (!user.IsActive)
        {
            return Error.Unauthorized("اسم المستخدم أو كلمة المرور غير صحيحة.");
        }

        var permissions = await _users.GetPermissionKeysAsync(user.Id, cancellationToken);
        var token = _tokenService.CreateAccessToken(user, permissions);

        var profile = new UserProfileDto(
            user.Id,
            user.UserName,
            user.Employee?.FullName ?? user.UserName,
            user.Role,
            user.Role.ToArabic(),
            user.MaxDiscountPercent,
            permissions);

        return new LoginResponse(token.Token, token.ExpiresAtUtc, profile);
    }
}
