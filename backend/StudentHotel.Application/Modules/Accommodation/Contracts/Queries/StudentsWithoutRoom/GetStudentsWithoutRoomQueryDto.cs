namespace StudentHotel.Application.Modules.Accommodation.Contracts.Queries.StudentsWithoutRoom;

public sealed class GetStudentsWithoutRoomQueryDto
{
    public required int Id { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required string Email { get; init; }
}
