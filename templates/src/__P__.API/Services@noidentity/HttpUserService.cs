using System.Security.Claims;
using __P__.Application.Contracts.Identity;

namespace __P__.API.Services;

/// <summary>Current user from the request principal (null while there is no authentication).</summary>
public class HttpUserService : IUserService
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public HttpUserService(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public string? GetUserId() => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
