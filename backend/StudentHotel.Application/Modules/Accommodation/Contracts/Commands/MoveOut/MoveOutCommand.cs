namespace StudentHotel.Application.Modules.Accommodation.Contracts.Commands.MoveOut;

/// <summary>
/// Moves a student out: ends the active contract, so its bed is free again.
/// </summary>
public class MoveOutCommand : IRequest<Unit>
{
    /// <summary>Set from the route (POST /Contracts/{id}/move-out).</summary>
    [JsonIgnore]
    public int ContractId { get; set; }

    public DateOnly EndDate { get; set; }
    public string? Note { get; set; }
}
