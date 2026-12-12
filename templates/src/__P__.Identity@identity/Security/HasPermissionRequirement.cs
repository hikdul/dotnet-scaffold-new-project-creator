using __P__.Core.Security;
using Microsoft.AspNetCore.Authorization;

namespace __P__.Identity.Security;

public record HasPermissionRequirement(Permissions Permission) : IAuthorizationRequirement;
