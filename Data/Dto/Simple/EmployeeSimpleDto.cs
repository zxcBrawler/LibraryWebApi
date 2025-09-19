namespace LibraryWebAPI.Data.Dto.Simple;

public class EmployeeSimpleDto
{
    public string PasswordHash { get; init; } = string.Empty;
    public string EmployeeNumber  {get; init; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public DateTime LastLoginDateTime { get; set; } 
    public long UserId { get; init; }
    public UserSimpleDto User { get; init; }
    public LibrarySimpleDto Library { get; init; }
}