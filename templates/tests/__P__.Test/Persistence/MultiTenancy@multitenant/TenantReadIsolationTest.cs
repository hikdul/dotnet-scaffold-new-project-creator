using __P__.Application.Contracts.Identity;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace __P__.Test.Persistence.MultiTenancy;

[TestClass]
public class TenantReadIsolationTest : BaseTestHelpers
{
    private static TestDbContext BuildContext(string nameDb, Guid? tenantId)
    {
        var tenant = Substitute.For<ITenantIdProvider>();
        tenant.GetTenantId().Returns(tenantId);
        var context = new TestDbContext(Options<TestDbContext>(nameDb), Substitute.For<IUserService>(), tenant);
        context.Database.EnsureCreated();
        return context;
    }

    private static async Task Seed(string nameDb, Guid tenantId, string name)
    {
        using var context = BuildContext(nameDb, tenantId);
        context.TenantEntities.Add(new TestTenantEntity { Name = name });
        await context.SaveChangesAsync();
    }

    [TestMethod]
    public async Task Queries_return_only_rows_of_the_current_tenant()
    {
        var nameDb = Guid.CreateVersion7().ToString();
        var tenantA = Guid.CreateVersion7();
        var tenantB = Guid.CreateVersion7();
        using var keepAlive = BuildContext(nameDb, tenantA);
        await Seed(nameDb, tenantA, "from-a");
        await Seed(nameDb, tenantB, "from-b");

        using var contextA = BuildContext(nameDb, tenantA);
        var names = await contextA.TenantEntities.Select(x => x.Name).ToListAsync();

        CollectionAssert.AreEqual(new[] { "from-a" }, names);
    }

    [TestMethod]
    public async Task Context_without_tenant_reads_nothing()
    {
        var nameDb = Guid.CreateVersion7().ToString();
        using var keepAlive = BuildContext(nameDb, null);
        await Seed(nameDb, Guid.CreateVersion7(), "row");

        using var noTenant = BuildContext(nameDb, null);

        Assert.AreEqual(0, await noTenant.TenantEntities.CountAsync());
    }

    [TestMethod]
    public async Task Filter_survives_a_model_built_first_without_tenant()
    {
        // The EF model is cached per process: building it with an empty tenant first
        // must not disable the filter for contexts created later.
        var nameDb = Guid.CreateVersion7().ToString();
        using var first = BuildContext(nameDb, null);
        _ = first.Model;
        var tenantA = Guid.CreateVersion7();
        await Seed(nameDb, tenantA, "from-a");
        await Seed(nameDb, Guid.CreateVersion7(), "from-b");

        using var contextA = BuildContext(nameDb, tenantA);

        Assert.AreEqual(1, await contextA.TenantEntities.CountAsync());
    }
}
