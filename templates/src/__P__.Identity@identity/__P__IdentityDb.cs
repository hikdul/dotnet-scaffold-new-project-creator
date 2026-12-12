using __P__.Identity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace __P__.Identity;

/// <summary>Identity database (users + permissions). Separate from __P__DbContext.</summary>
public class __P__IdentityDb : IdentityDbContext<User>
{
    public __P__IdentityDb(DbContextOptions<__P__IdentityDb> options)
        : base(options) { }

    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserPermission>(entity =>
        {
// #if MULTITENANT
            entity.HasKey(x => new { x.UserId, x.TenantId, x.Permission });
// #else
            entity.HasKey(x => new { x.UserId, x.Permission });
// #endif
            entity.Property(x => x.Permission).HasConversion<string>().HasMaxLength(100);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
