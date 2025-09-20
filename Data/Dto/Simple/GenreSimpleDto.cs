namespace LibraryWebAPI.Data.Dto.Simple;

public class GenreSimpleDto
{
    public long Id { get; init; }
    public string GenreName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}