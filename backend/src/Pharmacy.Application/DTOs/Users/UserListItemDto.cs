namespace Pharmacy.Application.DTOs.Users;

/// <summary>A row of the staff screen: the account, the person behind it, and the rights it carries.</summary>
public sealed record UserListItemDto(
    int Id,
    string UserName,
    string DisplayName,
    string? Phone,
    string Role,
    string RoleLabel,
    string? JobTitle,
    string? BranchName,
    int? BranchId,
    decimal MaxDiscountPercent,
    bool IsActive,
    IReadOnlyList<string> PermissionKeys);
