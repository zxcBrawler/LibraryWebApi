namespace LibraryWebAPI.Data.Dto.Request;

public class AddEmployeeRequestDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Email { get; set; }
    public required string EmployeeNumber  {get; init; }
    public required string Password { get; init; }
  
    public required DateOnly DateOfBirth { get; set; }
    public required long LibraryId { get; init; }
    public required long RoleId { get; init; }
}