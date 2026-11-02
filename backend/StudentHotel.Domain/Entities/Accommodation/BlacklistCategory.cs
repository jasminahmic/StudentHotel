namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// Why a student is on the blacklist. The free-text reason gives the details.
/// </summary>
public enum BlacklistCategory
{
    /// <summary>The student left without paying what they owe.</summary>
    UnpaidDebt = 1,

    /// <summary>The student damaged the room or hotel property.</summary>
    Damage = 2,

    /// <summary>The student broke the house rules.</summary>
    HouseRules = 3,

    Other = 4
}
