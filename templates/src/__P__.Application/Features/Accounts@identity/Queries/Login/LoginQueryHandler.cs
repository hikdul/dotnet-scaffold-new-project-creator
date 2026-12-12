using __P__.Application.Contracts.Identity;
using __P__.Application.Utilities.Mediator;

namespace __P__.Application.Features.Accounts.Queries.Login;

public class LoginQueryHandler : IRequestHandler<LoginQuery, AuthToken>
{
    private readonly IIdentityService identityService;

    public LoginQueryHandler(IIdentityService identityService)
    {
        this.identityService = identityService;
    }

    public Task<AuthToken> Handle(LoginQuery request) =>
        identityService.Login(request.Email.Trim(), request.Password);
}
