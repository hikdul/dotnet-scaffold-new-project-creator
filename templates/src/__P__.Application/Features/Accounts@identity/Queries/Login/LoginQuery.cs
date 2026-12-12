using __P__.Application.Contracts.Identity;
using __P__.Application.Utilities.Mediator;

namespace __P__.Application.Features.Accounts.Queries.Login;

public record LoginQuery(string Email, string Password) : IRequest<AuthToken>;
