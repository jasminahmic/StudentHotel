using System.ComponentModel.DataAnnotations;

namespace StudentHotel.Shared.Options;

/// <summary>
/// Typed settings from the "BackgroundJobs" section (story #15).
/// </summary>
public sealed class BackgroundJobsOptions
{
    public const string SectionName = "BackgroundJobs";

    /// <summary>false = the scheduler does not start jobs by itself ("Run now" still works).</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>How often the scheduler checks whether a job is due.</summary>
    [Range(5, 3600)] public int CheckIntervalSeconds { get; init; } = 60;
}
