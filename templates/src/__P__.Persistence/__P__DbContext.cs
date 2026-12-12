// #if MULTITENANT
using System.Linq.Expressions;
using System.Reflection;
// #endif
using __P__.Application.Contracts.Identity;
// #if MULTITENANT
using __P__.Application.Exceptions;
// #endif
using __P__.Core.Common;
using Microsoft.EntityFrameworkCore;

namespace __P__.Persistence;

/// <summary>
/// Main database context.
/// <list type="bullet">
/// <item>Auditing: <see cref="AuditEntity"/> fields are stamped on every save.</item>
// #if MULTITENANT
/// <item>Multi-tenancy: <see cref="ITenantEntity"/> rows get <c>TenantId</c> from
/// <see cref="ITenantIdProvider"/> on insert, and a global query filter limits
/// every read to the current tenant. The filter fails closed (no tenant = no rows).</item>
// #endif
/// </list>
/// Add a <c>DbSet&lt;T&gt;</c> per aggregate and its <c>IEntityTypeConfiguration&lt;T&gt;</c>
/// in <c>Configurations/</c>.
/// </summary>
public class __P__DbContext : DbContext
{
    private readonly IUserService userService;

// #if MULTITENANT
    /// <summary>
    /// Tenant of the current request; read by the global query filter. The EF model is
    /// cached per process, so the filter must always reference this member and never
    /// be replaced by "x => true" (that would disable isolation for every context).
    /// </summary>
    public Guid? CurrentTenantId { get; }

    public __P__DbContext(
        DbContextOptions<__P__DbContext> options,
        IUserService userService,
        ITenantIdProvider tenantIdProvider
    )
        : this((DbContextOptions)options, userService, tenantIdProvider) { }

    /// <summary>For derived contexts (e.g. tests) that need their own options type.</summary>
    protected __P__DbContext(DbContextOptions options, IUserService userService, ITenantIdProvider tenantIdProvider)
        : base(options)
    {
        this.userService = userService;
        CurrentTenantId = tenantIdProvider.GetTenantId();
    }
// #else
    public __P__DbContext(DbContextOptions<__P__DbContext> options, IUserService userService)
        : this((DbContextOptions)options, userService) { }

    /// <summary>For derived contexts (e.g. tests) that need their own options type.</summary>
    protected __P__DbContext(DbContextOptions options, IUserService userService)
        : base(options)
    {
        this.userService = userService;
    }
// #endif

    // Add DbSet<TEntity> properties here, e.g.:
    // public DbSet<CatalogItem> CatalogItems => Set<CatalogItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(__P__DbContext).Assembly);
// #if MULTITENANT
        ApplyTenantFilters(modelBuilder);
// #endif
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        BeforeSave();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        BeforeSave();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void BeforeSave()
    {
        StampAudit();
// #if MULTITENANT
        StampTenant();
// #endif
    }

    private void StampAudit()
    {
        var userId = userService.GetUserId();
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<AuditEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedDate = now;
                    entry.Entity.CreatedBy = userId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedDate = now;
                    entry.Entity.UpdatedBy = userId;
                    entry.Property(e => e.CreatedDate).IsModified = false;
                    entry.Property(e => e.CreatedBy).IsModified = false;
                    break;
            }
        }
    }
// #if MULTITENANT

    private void StampTenant()
    {
        foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (CurrentTenantId is not Guid tenantId || tenantId == Guid.Empty)
                        throw new TenantException($"Cannot create {entry.Entity.GetType().Name} without a tenant.");
                    entry.Entity.TenantId = tenantId; // always overwrite: callers never choose the tenant
                    break;
                case EntityState.Modified:
                    entry.Property(e => e.TenantId).IsModified = false; // a row never changes tenant
                    break;
            }
        }
    }

    private void ApplyTenantFilters(ModelBuilder modelBuilder)
    {
        var buildFilter = typeof(__P__DbContext).GetMethod(
            nameof(BuildTenantFilter),
            BindingFlags.NonPublic | BindingFlags.Static
        )!;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;
            if (!typeof(ITenantEntity).IsAssignableFrom(clrType) || entityType.BaseType is not null)
                continue; // filters go on the root type of a hierarchy only

            var filter = (LambdaExpression)buildFilter.MakeGenericMethod(clrType).Invoke(null, [this])!;
            modelBuilder.Entity(clrType).HasQueryFilter(filter);
            modelBuilder.Entity(clrType).HasIndex(nameof(ITenantEntity.TenantId));
        }
    }

    private static LambdaExpression BuildTenantFilter<TEntity>(__P__DbContext context)
        where TEntity : class, ITenantEntity
    {
        // Fail closed: with no tenant the comparison matches nothing.
        // NEVER return "_ => true" here (see CurrentTenantId).
        Expression<Func<TEntity, bool>> filter = x => x.TenantId == context.CurrentTenantId;
        return filter;
    }
// #endif
}
