namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.List;

/// <summary>
/// Paged list of contracts with optional filters. A filter that is null is not applied.
/// </summary>
public sealed class ListContractsQuery : BasePagedQuery<ListContractsQueryDto>
{
    /// <summary>Part of the student's name or e-mail, or of the room number.</summary>
    public string? Search { get; init; }
    public ContractStatus? Status { get; init; }
    public int? Floor { get; init; }
}
