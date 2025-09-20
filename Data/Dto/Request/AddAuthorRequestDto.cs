namespace LibraryWebAPI.Data.Dto.Request;

public class AddAuthorRequestDto
{
    public required string FirstName { get; set; }
    
    public required string LastName { get; set; }
  
    public string? MiddleName { get; set; }
    public DateTime BirthDate { get; set; }
}