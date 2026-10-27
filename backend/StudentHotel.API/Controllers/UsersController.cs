using StudentHotel.Application.Modules.Identity.Users.Commands.Create;
using StudentHotel.Application.Modules.Identity.Users.Commands.Delete;
using StudentHotel.Application.Modules.Identity.Users.Commands.ResendActivation;
using StudentHotel.Application.Modules.Identity.Users.Commands.Update;
using StudentHotel.Application.Modules.Identity.Users.Queries.EmailExists;
using StudentHotel.Application.Modules.Identity.Users.Queries.GetById;
using StudentHotel.Application.Modules.Identity.Users.Queries.List;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// User management: only the admin creates users and assigns roles.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthPolicies.Admin)]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateUserCommandDto>> Create(CreateUserCommand command, CancellationToken ct)
    {
        var result = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateUserCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteUserCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    [HttpGet("{id:int}")]
    public async Task<GetUserByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetUserByIdQuery { Id = id }, ct); // NotFoundException -> 404
    }

    [HttpGet]
    public async Task<PageResult<ListUsersQueryDto>> List([FromQuery] ListUsersQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// POST /Users/5/resend-activation -> new activation e-mail (the old link stops working)
    /// </summary>
    [HttpPost("{id:int}/resend-activation")]
    public async Task ResendActivation(int id, CancellationToken ct)
    {
        await sender.Send(new ResendActivationCommand { Id = id }, ct);
    }

    /// <summary>
    /// GET /Users/email-exists?email=ana@x.com&amp;excludeId=5 -> true / false
    /// </summary>
    [HttpGet("email-exists")]
    public async Task<bool> EmailExists([FromQuery] EmailExistsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
