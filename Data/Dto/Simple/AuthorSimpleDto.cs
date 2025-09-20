namespace LibraryWebAPI.Data.Dto.Simple;

public class AuthorSimpleDto
{
    public long Id { get; init; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public string? MiddleName { get; set; }

    public DateTime BirthDate { get; set; }
}