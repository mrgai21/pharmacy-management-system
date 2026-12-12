namespace Pharmacy.Application.DTOs.Users;

public sealed record PermissionOptionDto(string Key, string Name);

public sealed record BranchChoiceDto(int Id, string Name);

public sealed record RoleChoiceDto(string Value, string Label);

/// <summary>Everything the staff form needs to render itself: roles, the permission list and branches.</summary>
public sealed record UserFormOptionsDto(
    IReadOnlyList<RoleChoiceDto> Roles,
    IReadOnlyList<PermissionOptionDto> Permissions,
    IReadOnlyList<BranchChoiceDto> Branches);
