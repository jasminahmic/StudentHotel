namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// State of an accommodation contract.
/// </summary>
public enum ContractStatus
{
    /// <summary>The student lives in the room and takes one of its beds.</summary>
    Active = 1,

    /// <summary>The student moved out (story #9); the bed is free again.</summary>
    Ended = 2
}
