using __P__.Application.Contracts.Repositories;
using __P__.Core.Security;
using Microsoft.EntityFrameworkCore;

namespace __P__.Identity.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly __P__IdentityDb db;

    public PermissionRepository(__P__IdentityDb db)
    {
        this.db = db;
    }

// #if MULTITENANT
    public Task<bool> HasPermission(string userId, Guid tenantId, Permissions permission) =>
        db.UserPermissions.AnyAsync(x => x.UserId == userId && x.TenantId == tenantId && x.Permission == permission);
// #else
    public Task<bool> HasPermission(string userId, Permissions permission) =>
        db.UserPermissions.AnyAsync(x => x.UserId == userId && x.Permission == permission);
// #endif
}
