using Microsoft.AspNetCore.Identity;

namespace __P__.Identity.Models;

public class User : IdentityUser
{
// #if MULTITENANT
    /// <summary>
    /// Tenant the user works in; written to the JWT as the tenant claim.
    /// Placeholder onboarding: every registered user gets a new tenant.
    /// Define the real tenant model (invitations, several tenants per user...) in a spec.
    /// </summary>
    public Guid TenantId { get; set; }
// #endif
}
