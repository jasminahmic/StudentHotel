namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

public sealed class GenerateMonthlyChargesResultDto
{
    /// <summary>New charges created now.</summary>
    public required int Created { get; init; }

    /// <summary>Contracts that already had a charge for this month.</summary>
    public required int Skipped { get; init; }
}
