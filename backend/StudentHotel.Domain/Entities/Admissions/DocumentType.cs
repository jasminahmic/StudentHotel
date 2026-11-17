namespace StudentHotel.Domain.Entities.Admissions;

/// <summary>
/// Kind of document attached to an application.
/// </summary>
public enum DocumentType
{
    /// <summary>Transcript of grades.</summary>
    Transcript = 1,

    /// <summary>Household income certificate.</summary>
    IncomeCertificate = 2,

    /// <summary>Proof of residence (home address).</summary>
    Residence = 3,

    Other = 4
}
