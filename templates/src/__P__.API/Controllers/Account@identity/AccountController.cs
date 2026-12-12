using __P__.API.DTOs.Account;
using __P__.Application.Contracts.Identity;
using __P__.Application.Features.Accounts.Commands.RegisterUser;
using __P__.Application.Features.Accounts.Queries.Login;
using __P__.Application.Utilities.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace __P__.API.Controllers.Account;

[ApiController]
[Route("account")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly IMediator mediator;

    public AccountController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthToken>> Register(CredentialsRequest request) =>
        Ok(await mediator.Send(new RegisterUserCommand(request.Email, request.Password)));

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthToken>> Login(CredentialsRequest request) =>
        Ok(await mediator.Send(new LoginQuery(request.Email, request.Password)));
}
