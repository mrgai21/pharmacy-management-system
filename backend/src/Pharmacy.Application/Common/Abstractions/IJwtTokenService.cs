using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);

/// <summary>Issues the bearer token returned by login.</summary>
public interface IJwtTokenService
{
    AccessToken CreateAccessToken(AppUser user, IReadOnlyCollection<string> permissions);
}
