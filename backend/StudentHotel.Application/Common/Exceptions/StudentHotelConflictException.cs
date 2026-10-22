namespace StudentHotel.Application.Common.Exceptions;

public sealed class StudentHotelConflictException : Exception
{
    public StudentHotelConflictException(string message) : base(message) { }
}
