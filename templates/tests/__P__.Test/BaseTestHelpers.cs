using __P__.Application.Contracts.Identity;
using __P__.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace __P__.Test;

/// <summary>
/// Integration-test helpers (SQLite in-memory). Use a unique <c>nameDb</c> per test,
/// e.g. <c>Guid.CreateVersion7().ToString()</c>. Contexts built with the same
/// <c>nameDb</c> share one database while any of them is alive.
/// </summary>
public abstract class BaseTestHelpers
{
// #if MULTITENANT
    protected static __P__DbContext BuildDataBase(string nameDb, IUserService userService, ITenantIdProvider tenantIdProvider)
    {
        var context = new __P__DbContext(Options<__P__DbContext>(nameDb), userService, tenantIdProvider);
        context.Database.EnsureCreated();
        return context;
    }
// #else
    protected static __P__DbContext BuildDataBase(string nameDb, IUserService userService)
    {
        var context = new __P__DbContext(Options<__P__DbContext>(nameDb), userService);
        context.Database.EnsureCreated();
        return context;
    }
// #endif

    /// <summary>Options for any context over the shared in-memory database <paramref name="nameDb"/>.</summary>
    protected static DbContextOptions<TContext> Options<TContext>(string nameDb)
        where TContext : DbContext
    {
        // The connection must stay open: the in-memory database lives while a connection does.
        var connection = new SqliteConnection($"Data Source={nameDb};Mode=Memory;Cache=Shared");
        connection.Open();
        return new DbContextOptionsBuilder<TContext>().UseSqlite(connection).Options;
    }
}
