namespace StudentHotel.Domain.Entities.Admissions;

/// <summary>
/// State of a student's application.
/// </summary>
public enum ApplicationStatus
{
    /// <summary>The student sent the application; nobody has reviewed it yet.</summary>
    Submitted = 1,

    /// <summary>The student got a bed.</summary>
    Approved = 2,

    /// <summary>The application does not meet the conditions.</summary>
    Rejected = 3,

    /// <summary>The application is valid, but there are no beds left (waiting list).</summary>
    Waitlisted = 4
}
