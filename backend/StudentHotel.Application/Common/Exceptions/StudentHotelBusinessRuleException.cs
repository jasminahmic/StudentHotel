namespace StudentHotel.Application.Common.Exceptions;

/// <summary>
/// Represents an error that occurs when a business rule is violated.
///
/// Such errors do not indicate system issues (e.g., null reference),
/// but situations where a request cannot be executed because it would
/// violate business logic.
///
/// Example: moving a student into a room that has no free bed ("contracts.room_full").
/// </summary>
public sealed class StudentHotelBusinessRuleException : Exception
{
    public string Code { get; }

    public StudentHotelBusinessRuleException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    public StudentHotelBusinessRuleException(string code, string message, Exception? innerException)
        : base(message, innerException)
    {
        Code = code;
    }
}