using StudentHotel.Domain.Common;

namespace StudentHotel.Domain.Entities.Accommodation;

/// <summary>
/// Represents a room in the student hotel.
/// </summary>
public class RoomEntity : BaseEntity
{
    /// <summary>
    /// Room number shown on the door (e.g. 101, 2A). Unique.
    /// </summary>
    public string RoomNumber { get; set; }

    /// <summary>
    /// Floor the room is on (0 = ground floor).
    /// </summary>
    public int Floor { get; set; }

    /// <summary>
    /// Number of beds in the room.
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Indicates whether the room has its own bathroom.
    /// </summary>
    public bool HasPrivateBathroom { get; set; }

    /// <summary>
    /// Indicates whether the room can be used. Inactive rooms (e.g. under repair) get no new students.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Internal note about the room. (optional)
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// All contracts for this room (active and ended). Active ones take the beds.
    /// </summary>
    public ICollection<ContractEntity> Contracts { get; private set; } = new List<ContractEntity>();

    /// <summary>
    /// Single source of truth for technical/business constraints.
    /// Used in validators and EF configuration.
    /// </summary>
    public static class Constraints
    {
        public const int RoomNumberMaxLength = 10;
        public const string RoomNumberPattern = "^[A-Za-z0-9-]+$";

        public const int FloorMin = 0;
        public const int FloorMax = 20;

        public const int CapacityMin = 1;
        public const int CapacityMax = 6;

        public const int NoteMaxLength = 500;
    }
}
