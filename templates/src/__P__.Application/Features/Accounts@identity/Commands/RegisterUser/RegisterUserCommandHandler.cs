using __P__.Application.Contracts.Identity;
using __P__.Application.Utilities.Mediator;

namespace __P__.Application.Features.Accounts.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthToken>
{
    private readonly IIdentityService identityService;

    public RegisterUserCommandHandler(IIdentityService identityService)
    {
        this.identityService = identityService;
    }

    public Task<AuthToken> Handle(RegisterUserCommand request) =>
        identityService.Register(request.Email.Trim(), request.Password);
}
