namespace StudentHotel.Application.Modules.Accommodation.Blacklist;

/// <summary>
/// The reason rule is the same for create and update, so it is written once.
/// </summary>
public static class BlacklistValidationRules
{
    /// <summary>
    /// Required, and between the min and max length after trimming
    /// (the handler saves it trimmed).
    /// </summary>
    public static IRuleBuilderOptions<T, string> ValidBlacklistReason<T>(this IRuleBuilderInitial<T, string> rule) =>
        rule
            .Cascade(CascadeMode.Stop) // stop at first error, so Trim() never runs on null
            .NotEmpty().WithMessage("Reason is required.")
            .Must(v => v.Trim().Length >= BlacklistEntryEntity.Constraints.ReasonMinLength)
                .WithMessage($"Reason must be at least {BlacklistEntryEntity.Constraints.ReasonMinLength} characters long.")
            .Must(v => v.Trim().Length <= BlacklistEntryEntity.Constraints.ReasonMaxLength)
                .WithMessage($"Reason can be at most {BlacklistEntryEntity.Constraints.ReasonMaxLength} characters long.");
}
