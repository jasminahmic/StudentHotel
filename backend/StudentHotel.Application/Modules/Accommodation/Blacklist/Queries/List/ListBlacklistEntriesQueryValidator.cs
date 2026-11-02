namespace StudentHotel.Application.Modules.Accommodation.Blacklist.Queries.List;

public sealed class ListBlacklistEntriesQueryValidator
    : AbstractValidator<ListBlacklistEntriesQuery>
{
    public ListBlacklistEntriesQueryValidator()
    {
        RuleFor(x => x.Category)
            .IsInEnum().When(x => x.Category is not null)
            .WithMessage("Category is not valid.");

        RuleFor(x => x.AddedTo)
            .GreaterThanOrEqualTo(x => x.AddedFrom)
            .When(x => x.AddedFrom is not null && x.AddedTo is not null)
            .WithMessage("'Added to' cannot be before 'Added from'.");
    }
}
