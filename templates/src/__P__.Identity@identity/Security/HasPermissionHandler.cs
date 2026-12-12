using System.Security.Claims;
using __P__.Application.Contracts.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace __P__.Identity.Security;

/// <summary>
/// Grants <see cref="HasPermissionRequirement"/> only when the permission is stored
/// for the user<!-- #if MULTITENANT --> in the tenant of the token<!-- #endif -->. Fails closed: missing data = denied.
/// </summary>
public class HasPermissionHandler : AuthorizationHandler<HasPermissionRequirement>
{
    private readonly IPermissionRepository permissions;

    public HasPermissionHandler(IPermissionRepository permissions)
    {
        this.permissions = permissions;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        HasPermissionRequirement requirement
    )
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return;
// #if MULTITENANT

        if (!Guid.TryParse(context.User.FindFirstValue(AppClaimTypes.TenantId), out var tenantId) || tenantId == Guid.Empty)
            return;

        if (await permissions.HasPermission(userId, tenantId, requirement.Permission))
            context.Succeed(requirement);
// #else

        if (await permissions.HasPermission(userId, requirement.Permission))
            context.Succeed(requirement);
// #endif
    }
}
