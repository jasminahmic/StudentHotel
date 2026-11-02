namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// Where an absence notice stands today. Calculated from its dates and never stored,
/// so it cannot go out of date.
/// </summary>
public enum AbsenceStatus
{
    /// <summary>The student has not left yet.</summary>
    Upcoming = 1,

    /// <summary>The student is away today.</summary>
    Away = 2,

    /// <summary>The student is back (or has moved out in the meantime).</summary>
    Finished = 3
}
