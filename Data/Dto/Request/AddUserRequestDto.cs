namespace LibraryWebAPI.Data.Dto.Request;

public class AddUserRequestDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Password { get; set; }
    public string? Email { get; set; }
}