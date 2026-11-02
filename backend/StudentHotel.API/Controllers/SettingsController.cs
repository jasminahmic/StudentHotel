using StudentHotel.Application.Modules.Settings.Commands.Update;
using StudentHotel.Application.Modules.Settings.Queries.Get;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Hotel settings (story #14): monthly price and due day for new charges.
/// Admin edits them; reception can read them.
/// </summary>
[ApiController]
[Route("[controller]")]
public class SettingsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// GET /Settings -> current monthly price and due day
    /// </summary>
    [HttpGet]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<GetAppSettingsQueryDto> Get(CancellationToken ct)
    {
        return await sender.Send(new GetAppSettingsQuery(), ct);
    }

    /// <summary>
    /// PUT /Settings -> admin saves new values (only new charges use them)
    /// </summary>
    [HttpPut]
    [Authorize(Policy = AuthPolicies.Admin)]
    public async Task Update(UpdateAppSettingsCommand command, CancellationToken ct)
    {
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }
}
