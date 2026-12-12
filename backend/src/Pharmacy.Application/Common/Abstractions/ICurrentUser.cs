using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>The authenticated caller of the current request.</summary>
public interface ICurrentUser
{
    int? UserId { get; }
    string? UserName { get; }
    UserRole? Role { get; }
    bool IsAuthenticated { get; }
    IReadOnlyCollection<string> Permissions { get; }
}
