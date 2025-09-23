namespace LibraryWebAPI.Data.Dto.Simple;

public class UserSimpleDto
{
    public long Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    
    public RoleSimpleDto Role { get; init; }
    
}