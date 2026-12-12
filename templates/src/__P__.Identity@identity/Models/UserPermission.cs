using __P__.Core.Security;

namespace __P__.Identity.Models;

/// <summary>A permission granted to a user<!-- #if MULTITENANT --> inside one tenant<!-- #endif -->.</summary>
public class UserPermission
{
    public string UserId { get; set; } = string.Empty;
// #if MULTITENANT
    public Guid TenantId { get; set; }
// #endif
    public Permissions Permission { get; set; }
}
