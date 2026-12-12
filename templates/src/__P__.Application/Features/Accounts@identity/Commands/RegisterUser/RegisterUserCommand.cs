using __P__.Application.Contracts.Identity;
using __P__.Application.Utilities.Mediator;

namespace __P__.Application.Features.Accounts.Commands.RegisterUser;

public record RegisterUserCommand(string Email, string Password) : IRequest<AuthToken>;
