using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.List;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.My;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Queries.MySummary;
using StudentHotel.Shared.Constants;

namespace StudentHotel.API.Controllers;

/// <summary>
/// Monthly charges: reception (or admin) generates them for a month and sees the list;
/// a student sees only their own charges.
/// </summary>
[ApiController]
[Route("[controller]")]
public class MonthlyChargesController(ISender sender) : ControllerBase
{
    /// <summary>
    /// POST /MonthlyCharges/generate -> create the charges for one month (skips existing ones)
    /// </summary>
    [HttpPost("generate")]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<GenerateMonthlyChargesResultDto> Generate(GenerateMonthlyChargesCommand command, CancellationToken ct)
    {
        return await sender.Send(command, ct);
    }

    [HttpGet]
    [Authorize(Policy = AuthPolicies.AdminOrReceptionist)]
    public async Task<PageResult<ListMonthlyChargesQueryDto>> List([FromQuery] ListMonthlyChargesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /MonthlyCharges/my -> the logged-in student's own charges
    /// </summary>
    [HttpGet("my")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<PageResult<ListMyChargesQueryDto>> My([FromQuery] ListMyChargesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>
    /// GET /MonthlyCharges/my/summary -> how many charges and how much the student still owes
    /// </summary>
    [HttpGet("my/summary")]
    [Authorize(Policy = AuthPolicies.Student)]
    public async Task<GetMyChargesSummaryQueryDto> MySummary(CancellationToken ct)
    {
        return await sender.Send(new GetMyChargesSummaryQuery(), ct);
    }
}
