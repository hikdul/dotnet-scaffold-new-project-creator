using __P__.Application.Contracts.Identity;
using __P__.Application.Contracts.Repositories;
using __P__.Identity.Models;
using __P__.Identity.Repositories;
using __P__.Identity.Security;
using __P__.Identity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace __P__.Identity;

public static class RegisterIdentityServices
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<__P__IdentityDb>(options => options.__USE_DB__(connectionString));

        services
            .AddIdentityCore<User>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<__P__IdentityDb>();

        services.AddHttpContextAccessor();
        services.AddScoped<IUserService, UserService>();
// #if MULTITENANT
        services.AddScoped<ITenantIdProvider, TenantIdProvider>();
// #endif
        services.AddScoped<JwtTokenFactory>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();

        // Dynamic permissions: [CanDo(Permissions.X)]
        services.AddScoped<IAuthorizationHandler, HasPermissionHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, HasPermissionPolicyProvider>();

        return services;
    }
}
