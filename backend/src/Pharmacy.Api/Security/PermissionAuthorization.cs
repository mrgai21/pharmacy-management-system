using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Api.Security;

/// <summary>One right an endpoint needs, named by the key stored in the Permissions table.</summary>
public sealed record PermissionRequirement(string Key) : IAuthorizationRequirement;

/// <summary>
/// Lets a request through when the signed-in user holds the permission. The administrator role holds
/// every permission, so the pharmacy can never lock itself out of its own administration screens.
/// </summary>
public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var isAdministrator = context.User.IsInRole(UserRole.Administrator.ToString());
        var holdsPermission = context.User
            .FindAll("permission")
            .Any(claim => string.Equals(claim.Value, requirement.Key, StringComparison.OrdinalIgnoreCase));

        if (isAdministrator || holdsPermission)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

/// <summary>
/// Builds a policy for every "perm:key" name a controller asks for, so adding a guarded endpoint needs
/// no registration: the key in the attribute is the whole wiring.
/// </summary>
public sealed class PermissionPolicyProvider : IAuthorizationPolicyProvider
{
    public const string Prefix = "perm:";

    private readonly DefaultAuthorizationPolicyProvider _fallback;

    public PermissionPolicyProvider(IOptions<AuthorizationOptions> options) =>
        _fallback = new DefaultAuthorizationPolicyProvider(options);

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _fallback.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _fallback.GetFallbackPolicyAsync();

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            return _fallback.GetPolicyAsync(policyName);
        }

        var key = policyName[Prefix.Length..].Trim();

        var policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new PermissionRequirement(key))
            .Build();

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
