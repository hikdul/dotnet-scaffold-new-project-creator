using __P__.Core.Security;
using Microsoft.AspNetCore.Authorization;

namespace __P__.Identity.Security;

/// <summary>
/// Requires an authenticated user that has <paramref name="permission"/>:
/// <c>[CanDo(Permissions.ManageSettings)]</c>. Resolved by
/// <see cref="HasPermissionPolicyProvider"/> + <see cref="HasPermissionHandler"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class CanDoAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "CanDo:";

    public Permissions Permission { get; }

    public CanDoAttribute(Permissions permission)
    {
        Permission = permission;
        Policy = PolicyPrefix + permission;
    }
}
