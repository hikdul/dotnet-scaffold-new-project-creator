using __P__.Core.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace __P__.Identity.Security;

/// <summary>Builds the "CanDo:&lt;Permission&gt;" policies on demand; other policies go to the default provider.</summary>
public class HasPermissionPolicyProvider : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider fallback;

    public HasPermissionPolicyProvider(IOptions<AuthorizationOptions> options)
    {
        fallback = new DefaultAuthorizationPolicyProvider(options);
    }

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (
            policyName.StartsWith(CanDoAttribute.PolicyPrefix, StringComparison.Ordinal)
            && Enum.TryParse<Permissions>(policyName[CanDoAttribute.PolicyPrefix.Length..], out var permission)
        )
        {
            var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new HasPermissionRequirement(permission))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return fallback.GetPolicyAsync(policyName);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => fallback.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => fallback.GetFallbackPolicyAsync();
}
