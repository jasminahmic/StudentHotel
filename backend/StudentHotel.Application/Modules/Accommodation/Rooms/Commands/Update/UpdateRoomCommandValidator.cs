using System.Text.RegularExpressions;

namespace StudentHotel.Application.Modules.Accommodation.Rooms.Commands.Update;

public sealed class UpdateRoomCommandValidator
    : AbstractValidator<UpdateRoomCommand>
{
    public UpdateRoomCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        // Checked trimmed, the same way the handler saves it (" 2a " -> "2A")
        RuleFor(x => x.RoomNumber)
            .Cascade(CascadeMode.Stop) // stop at first error, so Trim() never runs on null
            .NotEmpty().WithMessage("Room number is required.")
            .Must(v => v.Trim().Length <= RoomEntity.Constraints.RoomNumberMaxLength).WithMessage($"Room number can be at most {RoomEntity.Constraints.RoomNumberMaxLength} characters long.")
            .Must(v => Regex.IsMatch(v.Trim(), RoomEntity.Constraints.RoomNumberPattern)).WithMessage("Room number can contain only letters, digits and '-'.");

        RuleFor(x => x.Floor)
            .InclusiveBetween(RoomEntity.Constraints.FloorMin, RoomEntity.Constraints.FloorMax)
            .WithMessage($"Floor must be between {RoomEntity.Constraints.FloorMin} and {RoomEntity.Constraints.FloorMax}.");

        RuleFor(x => x.Capacity)
            .InclusiveBetween(RoomEntity.Constraints.CapacityMin, RoomEntity.Constraints.CapacityMax)
            .WithMessage($"Capacity must be between {RoomEntity.Constraints.CapacityMin} and {RoomEntity.Constraints.CapacityMax} beds.");

        RuleFor(x => x.Note)
            .MaximumLength(RoomEntity.Constraints.NoteMaxLength).WithMessage($"Note can be at most {RoomEntity.Constraints.NoteMaxLength} characters long.");
    }
}
