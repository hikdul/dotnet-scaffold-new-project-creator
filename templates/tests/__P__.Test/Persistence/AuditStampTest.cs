using __P__.Application.Contracts.Identity;
using NSubstitute;

namespace __P__.Test.Persistence;

[TestClass]
public class AuditStampTest : BaseTestHelpers
{
    private static TestDbContext BuildContext(string nameDb, string? userId)
    {
        var userService = Substitute.For<IUserService>();
        userService.GetUserId().Returns(userId);
// #if MULTITENANT
        var tenant = Substitute.For<ITenantIdProvider>();
        tenant.GetTenantId().Returns(Guid.CreateVersion7());
        var context = new TestDbContext(Options<TestDbContext>(nameDb), userService, tenant);
// #else
        var context = new TestDbContext(Options<TestDbContext>(nameDb), userService);
// #endif
        context.Database.EnsureCreated();
        return context;
    }

    [TestMethod]
    public async Task Added_entity_gets_created_by_and_created_date()
    {
        using var context = BuildContext(Guid.CreateVersion7().ToString(), "user-1");
        var before = DateTime.UtcNow;
        var entity = new TestAuditedEntity { Name = "first" };

        context.AuditedEntities.Add(entity);
        await context.SaveChangesAsync();

        Assert.AreEqual("user-1", entity.CreatedBy);
        Assert.IsTrue(entity.CreatedDate >= before);
        Assert.IsNull(entity.UpdatedBy);
        Assert.IsNull(entity.UpdatedDate);
    }

    [TestMethod]
    public async Task Modified_entity_gets_updated_by_and_keeps_created_values()
    {
        var nameDb = Guid.CreateVersion7().ToString();
        using var creator = BuildContext(nameDb, "creator");
        var entity = new TestAuditedEntity { Name = "first" };
        creator.AuditedEntities.Add(entity);
        await creator.SaveChangesAsync();
        var createdDate = entity.CreatedDate;

        using var editor = BuildContext(nameDb, "editor");
        var loaded = await editor.AuditedEntities.FindAsync(entity.Id);
        loaded!.Name = "second";
        loaded.CreatedBy = "someone-else";
        await editor.SaveChangesAsync();

        using var reader = BuildContext(nameDb, "reader");
        var saved = await reader.AuditedEntities.FindAsync(entity.Id);
        Assert.AreEqual("editor", saved!.UpdatedBy);
        Assert.IsNotNull(saved.UpdatedDate);
        Assert.AreEqual("creator", saved.CreatedBy);
        Assert.AreEqual(createdDate, saved.CreatedDate);
    }
}
