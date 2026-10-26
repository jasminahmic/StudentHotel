namespace StudentHotel.Application.Modules.Accommodation.Rooms.Queries.RoomNumberExists;

public sealed class RoomNumberExistsQueryValidator
    : AbstractValidator<RoomNumberExistsQuery>
{
    public RoomNumberExistsQueryValidator()
    {
        RuleFor(x => x.RoomNumber)
            .NotEmpty().WithMessage("Room number is required.")
            .MaximumLength(RoomEntity.Constraints.RoomNumberMaxLength);
    }
}
