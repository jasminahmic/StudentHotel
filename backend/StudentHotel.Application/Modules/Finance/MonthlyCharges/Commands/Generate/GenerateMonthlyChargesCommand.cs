namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

/// <summary>
/// Creates the monthly charges for one month: one charge for every active contract
/// (moved in, not moved out yet) that starts by the end of that month. Safe to run twice:
/// contracts that already have a charge for the month are skipped.
/// </summary>
public class GenerateMonthlyChargesCommand : IRequest<GenerateMonthlyChargesResultDto>
{
    public int Year { get; set; }
    public int Month { get; set; }
}
