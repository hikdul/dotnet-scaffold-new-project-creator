using System.Security.Claims;
using __P__.Application.Contracts.Repositories;
using __P__.Core.Security;
using __P__.Identity.Security;
using Microsoft.AspNetCore.Authorization;
using NSubstitute;

namespace __P__.Test.Identity.Security;

[TestClass]
public class HasPermissionHandlerTest
{
    private static readonly HasPermissionRequirement Requirement = new(Permissions.ManageSettings);
// #if MULTITENANT
    private static readonly Guid TenantId = Guid.CreateVersion7();
// #endif

    private static async Task<bool> Authorize(IPermissionRepository repository, params Claim[] claims)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(claims, claims.Length == 0 ? null : "test"));
        var context = new AuthorizationHandlerContext([Requirement], user, null);
        await new HasPermissionHandler(repository).HandleAsync(context);
        return context.HasSucceeded;
    }

    [TestMethod]
    public async Task User_with_the_permission_is_authorized()
    {
        var repository = Substitute.For<IPermissionRepository>();
// #if MULTITENANT
        repository.HasPermission("user-1", TenantId, Permissions.ManageSettings).Returns(true);

        Assert.IsTrue(await Authorize(repository,
            new Claim(ClaimTypes.NameIdentifier, "user-1"),
            new Claim(AppClaimTypes.TenantId, TenantId.ToString())));
// #else
        repository.HasPermission("user-1", Permissions.ManageSettings).Returns(true);

        Assert.IsTrue(await Authorize(repository, new Claim(ClaimTypes.NameIdentifier, "user-1")));
// #endif
    }

    [TestMethod]
    public async Task User_without_the_permission_is_denied()
    {
        var repository = Substitute.For<IPermissionRepository>();

// #if MULTITENANT
        Assert.IsFalse(await Authorize(repository,
            new Claim(ClaimTypes.NameIdentifier, "user-1"),
            new Claim(AppClaimTypes.TenantId, TenantId.ToString())));
// #else
        Assert.IsFalse(await Authorize(repository, new Claim(ClaimTypes.NameIdentifier, "user-1")));
// #endif
    }

    [TestMethod]
    public async Task Anonymous_user_is_denied()
    {
        Assert.IsFalse(await Authorize(Substitute.For<IPermissionRepository>()));
    }
// #if MULTITENANT

    [TestMethod]
    public async Task User_without_tenant_claim_is_denied()
    {
        var repository = Substitute.For<IPermissionRepository>();
        repository.HasPermission(Arg.Any<string>(), Arg.Any<Guid>(), Arg.Any<Permissions>()).Returns(true);

        Assert.IsFalse(await Authorize(repository, new Claim(ClaimTypes.NameIdentifier, "user-1")));
    }
// #endif
}
