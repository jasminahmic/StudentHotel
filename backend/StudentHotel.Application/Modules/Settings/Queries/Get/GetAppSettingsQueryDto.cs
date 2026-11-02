namespace StudentHotel.Application.Modules.Settings.Queries.Get;

public sealed class GetAppSettingsQueryDto
{
    /// <summary>Price of one bed for one month (used for new charges).</summary>
    public required decimal MonthlyPrice { get; init; }

    /// <summary>Day of the month by which a charge must be paid (1-28).</summary>
    public required int DueDay { get; init; }

    /// <summary>When the settings were last changed (null = never since the seed).</summary>
    public DateTime? ModifiedAtUtc { get; init; }
}
