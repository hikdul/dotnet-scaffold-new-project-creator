using __P__.Application.Contracts.Identity;
using __P__.Core.Common;
using __P__.Persistence;
using Microsoft.EntityFrameworkCore;

namespace __P__.Test.Persistence;

/// <summary>
/// __P__DbContext plus test-only entities, so the base behavior (auditing,
/// tenant rules) is tested without depending on real domain entities.
/// </summary>
public class TestDbContext : __P__DbContext
{
// #if MULTITENANT
    public TestDbContext(DbContextOptions<TestDbContext> options, IUserService userService, ITenantIdProvider tenantIdProvider)
        : base(options, userService, tenantIdProvider) { }

    public DbSet<TestTenantEntity> TenantEntities => Set<TestTenantEntity>();
// #else
    public TestDbContext(DbContextOptions<TestDbContext> options, IUserService userService)
        : base(options, userService) { }
// #endif

    public DbSet<TestAuditedEntity> AuditedEntities => Set<TestAuditedEntity>();
}

public class TestAuditedEntity : AuditEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Name { get; set; } = string.Empty;
}
// #if MULTITENANT

public class TestTenantEntity : AuditEntity, ITenantEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
}
// #endif
