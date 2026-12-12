using __P__.Application.Contracts.Identity;
using __P__.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace __P__.Test.Persistence.MultiTenancy;

[TestClass]
public class TenantWriteStampTest : BaseTestHelpers
{
    private static TestDbContext BuildContext(string nameDb, Guid? tenantId)
    {
        var tenant = Substitute.For<ITenantIdProvider>();
        tenant.GetTenantId().Returns(tenantId);
        var context = new TestDbContext(Options<TestDbContext>(nameDb), Substitute.For<IUserService>(), tenant);
        context.Database.EnsureCreated();
        return context;
    }

    [TestMethod]
    public async Task Tenant_entity_gets_the_current_tenant_even_if_another_was_set()
    {
        var tenantId = Guid.CreateVersion7();
        using var context = BuildContext(Guid.CreateVersion7().ToString(), tenantId);
        var entity = new TestTenantEntity { Name = "a", TenantId = Guid.CreateVersion7() };

        context.TenantEntities.Add(entity);
        await context.SaveChangesAsync();

        Assert.AreEqual(tenantId, entity.TenantId);
    }

    [TestMethod]
    public async Task Tenant_entity_cannot_be_created_without_tenant()
    {
        using var context = BuildContext(Guid.CreateVersion7().ToString(), null);
        context.TenantEntities.Add(new TestTenantEntity { Name = "a" });

        await Assert.ThrowsExactlyAsync<TenantException>(() => context.SaveChangesAsync());
    }

    [TestMethod]
    public async Task Tenant_id_is_not_changed_on_update()
    {
        var nameDb = Guid.CreateVersion7().ToString();
        var tenantId = Guid.CreateVersion7();
        using var context = BuildContext(nameDb, tenantId);
        var entity = new TestTenantEntity { Name = "a" };
        context.TenantEntities.Add(entity);
        await context.SaveChangesAsync();

        entity.TenantId = Guid.CreateVersion7();
        entity.Name = "b";
        await context.SaveChangesAsync();

        using var reader = BuildContext(nameDb, tenantId);
        var saved = await reader.TenantEntities.AsNoTracking().SingleAsync(x => x.Id == entity.Id);
        Assert.AreEqual(tenantId, saved.TenantId);
        Assert.AreEqual("b", saved.Name);
    }
}
