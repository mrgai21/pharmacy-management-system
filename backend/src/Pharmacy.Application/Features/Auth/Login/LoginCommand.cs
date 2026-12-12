using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Auth.Login;

public sealed record LoginCommand(string UserName, string Password) : ICommand<LoginResponse>;

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    UserProfileDto User);

public sealed record UserProfileDto(
    int Id,
    string UserName,
    string DisplayName,
    UserRole Role,
    string RoleLabel,
    decimal MaxDiscountPercent,
    IReadOnlyList<string> Permissions);
