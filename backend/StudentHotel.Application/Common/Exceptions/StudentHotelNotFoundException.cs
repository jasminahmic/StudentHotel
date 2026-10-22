namespace StudentHotel.Application.Common.Exceptions;

public sealed class StudentHotelNotFoundException : Exception
{
    public StudentHotelNotFoundException(string message) : base(message) { }
}
