using __P__.Application.Contracts.Persistence;
using __P__.Application.Contracts.Repositories;
using __P__.Persistence.Repositories;
using __P__.Persistence.UnitsOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace __P__.Persistence;

public static class RegisterPersistenceServices
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<__P__DbContext>(options => options.__USE_DB__(connectionString));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWorkEFCore>();
        // Register entity-specific repositories here, e.g.:
        // services.AddScoped<IRepositoryCatalogItem, CatalogItemRepository>();

        return services;
    }
}
