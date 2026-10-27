namespace StudentHotel.Application.Modules.Identity.Users.Commands.Update;

public sealed class UpdateUserCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }
    public required string Firstname { get; set; }
    public required string Lastname { get; set; }
    public required string Email { get; set; }
    public UserRole? Role { get; set; }
    public bool IsEnabled { get; set; }
}
