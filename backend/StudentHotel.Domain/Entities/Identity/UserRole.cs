namespace StudentHotel.Domain.Entities.Identity;

/// <summary>
/// The one role the admin picks for a user. In the database it is stored
/// as the boolean flags on StudentHotelUserEntity (IsAdmin, IsReceptionist, ...).
/// </summary>
public enum UserRole
{
    Admin = 1,
    Receptionist = 2,
    Student = 3,
    KitchenStaff = 4
}
