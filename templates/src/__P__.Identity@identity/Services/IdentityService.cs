using __P__.Application.Contracts.Identity;
using __P__.Application.Exceptions;
using __P__.Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace __P__.Identity.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<User> userManager;
    private readonly JwtTokenFactory tokenFactory;

    public IdentityService(UserManager<User> userManager, JwtTokenFactory tokenFactory)
    {
        this.userManager = userManager;
        this.tokenFactory = tokenFactory;
    }

    public async Task<AuthToken> Register(string email, string password)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
            throw new AppValidationException("Email is already registered.");

        var user = new User
        {
            UserName = email,
            Email = email,
// #if MULTITENANT
            TenantId = Guid.CreateVersion7(),
// #endif
        };
        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new AppValidationException(result.Errors.Select(e => e.Description));

        return tokenFactory.Create(user);
    }

    public async Task<AuthToken> Login(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !await userManager.CheckPasswordAsync(user, password))
            throw new AuthenticationException("Invalid credentials.");

        return tokenFactory.Create(user);
    }
}
