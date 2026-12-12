namespace Pharmacy.Application.DTOs.Users;

public sealed record UserListItemDto(
    int Id,
    string UserName,
    string DisplayName,
    string Role,
    string RoleLabel,
    string? JobTitle,
    string? BranchName,
    decimal MaxDiscountPercent,
    bool IsActive);
