using StudentHotel.Application.Modules.Auth.Commands.Login;
using StudentHotel.Application.Modules.Auth.Commands.Logout;
using StudentHotel.Application.Modules.Auth.Commands.Refresh;
using StudentHotel.Application.Modules.Auth.Commands.Activate;
using StudentHotel.Application.Modules.Auth.Commands.ChangePassword;
using StudentHotel.Application.Modules.Auth.Queries.ActivationInfo;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginCommandDto>> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginCommandDto>> Refresh([FromBody] RefreshTokenCommand command, CancellationToken ct)
    {
        return Ok(await mediator.Send(command, ct));
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task Logout([FromBody] LogoutCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    /// <summary>
    /// GET api/auth/activation-info?token=... -> name and e-mail, or 404 if the link is invalid/expired
    /// </summary>
    [HttpGet("activation-info")]
    [AllowAnonymous]
    public async Task<GetActivationInfoQueryDto> ActivationInfo([FromQuery] GetActivationInfoQuery query, CancellationToken ct)
    {
        return await mediator.Send(query, ct);
    }

    /// <summary>
    /// POST api/auth/activate -> sets the password from the activation link (204), or 409 if the link is invalid/expired
    /// </summary>
    [HttpPost("activate")]
    [AllowAnonymous]
    public async Task Activate([FromBody] ActivateAccountCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }

    /// <summary>
    /// POST api/auth/change-password -> any logged-in user changes their own password (204),
    /// 409 "auth.wrong_password" if the current password is wrong
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task ChangePassword([FromBody] ChangePasswordCommand command, CancellationToken ct)
    {
        await mediator.Send(command, ct);
    }
}