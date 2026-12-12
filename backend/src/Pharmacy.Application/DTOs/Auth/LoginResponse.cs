using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Auth;

/// <summary>What a successful login returns.</summary>
public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    UserProfileDto User);

/// <summary>The signed-in user, as the app needs them.</summary>
public sealed record UserProfileDto(
    int Id,
    string UserName,
    string DisplayName,
    UserRole Role,
    string RoleLabel,
    decimal MaxDiscountPercent,
    IReadOnlyList<string> Permissions);
