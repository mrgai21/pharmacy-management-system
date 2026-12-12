using Pharmacy.Application.DTOs.Users;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class UserMappings
{
    public static UserListItemDto ToDto(this AppUser user) =>
        new(
            user.Id,
            user.UserName,
            user.Employee?.FullName ?? user.UserName,
            user.Employee?.Phone,
            user.Role.ToString(),
            user.Role.ToArabic(),
            user.Employee?.JobTitle,
            user.Employee?.Branch?.Name,
            user.Employee?.BranchId,
            user.MaxDiscountPercent,
            user.IsActive,
            user.Permissions
                .Select(grant => grant.Permission?.Key)
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .Select(key => key!)
                .OrderBy(key => key)
                .ToList());
}
