namespace StudentHotel.Application.Modules.Finance.Payments.Queries.IsPaid;

public sealed class IsStudentPaidQueryDto
{
    public required int StudentId { get; init; }
    public required int Year { get; init; }
    public required int Month { get; init; }

    /// <summary>false = the student has no charge for this month (does not live here, or it was not generated yet).</summary>
    public required bool HasCharge { get; init; }

    /// <summary>true only when the student has a charge for this month and it is paid.</summary>
    public required bool IsPaid { get; init; }
}
