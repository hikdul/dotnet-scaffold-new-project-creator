using __P__.Core.Security;
using __P__.Identity.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace __P__.Test.Identity.Security;

[TestClass]
public class HasPermissionPolicyProviderTest
{
    private static readonly HasPermissionPolicyProvider Provider = new(Options.Create(new AuthorizationOptions()));

    [TestMethod]
    public async Task CanDo_policy_requires_the_permission()
    {
        var policy = await Provider.GetPolicyAsync(new CanDoAttribute(Permissions.ManageSettings).Policy!);

        Assert.IsNotNull(policy);
        var requirement = policy.Requirements.OfType<HasPermissionRequirement>().Single();
        Assert.AreEqual(Permissions.ManageSettings, requirement.Permission);
    }

    [TestMethod]
    public async Task Unknown_permission_has_no_policy()
    {
        Assert.IsNull(await Provider.GetPolicyAsync(CanDoAttribute.PolicyPrefix + "DoesNotExist"));
    }
}
