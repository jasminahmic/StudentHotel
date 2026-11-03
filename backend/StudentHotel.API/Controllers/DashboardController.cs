using StudentHotel.Application.Modules.Dashboard.Queries.Charts;
using StudentHotel.Application.Modules.Dashboard.Queries.Reception;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Numbers for the start pages (story #14) and the dashboard charts (story #16).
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

    /// <summary>
    /// GET /Dashboard/charts?months=6 -> charges and residents per month, payment methods,
    /// beds per floor (story #16). Months: 3-12, default 6. Reception only (admin gets 403).
    /// </summary>
    [HttpGet("charts")]
    [Authorize(Policy = AuthPolicies.Receptionist)]
    public async Task<GetDashboardChartsQueryDto> Charts([FromQuery] GetDashboardChartsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }
}
