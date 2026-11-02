using StudentHotel.Application.Modules.Dashboard.Queries.Reception;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Numbers for the start pages (story #14).
/// </summary>
[ApiController]
[Route("[controller]")]
public class DashboardController(ISender sender) : ControllerBase
{
    /// <summary>
    /// GET /Dashboard/reception -> beds, residents, away now, this month's charges, planned move-outs
    /// </summary>
    [HttpGet("reception")]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<GetReceptionDashboardQueryDto> Reception(CancellationToken ct)
    {
        return await sender.Send(new GetReceptionDashboardQuery(), ct);
    }
}
