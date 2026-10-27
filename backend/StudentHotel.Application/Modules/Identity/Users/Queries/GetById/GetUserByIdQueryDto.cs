namespace StudentHotel.Application.Modules.Identity.Users.Queries.GetById;

public class GetUserByIdQueryDto
{
    public required int Id { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required string Email { get; init; }
    public required UserRole? Role { get; init; }
    public required bool IsEnabled { get; init; }
    public required DateTime? ActivatedAtUtc { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
